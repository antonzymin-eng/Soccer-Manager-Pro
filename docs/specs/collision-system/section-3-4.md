## 3.4 Integration with Game Loop

### 3.4.1 CollisionSystem Class

```csharp
/// <summary>
/// Main collision system class.
/// Orchestrates spatial partitioning, detection, and response phases.
/// 
/// Usage:
///   Called once per frame by Match Simulator after Agent Movement and Ball Physics updates.
///   All agent positions must be finalized before calling UpdateCollisions().
/// 
/// Thread safety: NOT thread-safe. Single-threaded execution only.
/// Memory: Zero heap allocations during UpdateCollisions() after initialization.
/// </summary>
public class CollisionSystem
{
    // ================================================================
    // PRIVATE FIELDS
    // ================================================================
    
    private readonly SpatialHashGrid _spatialHash;
    private CollisionPairBitfield _processedPairs;
    private DeterministicRNG _rng;

    // Per-agent accumulator arrays, allocated at construction and cleared each pass.
    private Vector3[] _pendingVelocityImpulse, _pendingPositionCorrection;
    private bool[] _pendingGrounded, _pendingStumble;
    private float[] _pendingImpactForce;
    
    // Contact-onset tracking (FR-07, ERR-003-011). Pairs in agent-agent contact this frame and on
    // the previous frame. The only cross-frame state in this class; serialized through
    // CollisionContactState so a restore mid-contact does not re-emit a spent onset.
    private CollisionPairBitfield _contactPairsThisFrame;
    private CollisionPairBitfield _contactPairsPrevFrame;
    
    // Buffers for collision events (reused each frame)
    private readonly List<CollisionEvent> _collisionEvents;
    private int _collisionEventCount;
    
    // Agent reference for team lookup (set each frame)
    private Agent[] _agentRefs;
    
    // ================================================================
    // CONSTRUCTOR
    // ================================================================
    
    /// <summary>
    /// Initializes the collision system with pre-allocated buffers.
    /// Called once at simulation initialization.
    /// </summary>
    public CollisionSystem(int agentCapacity = 22)
    {
        _spatialHash = new SpatialHashGrid();
        _processedPairs = new CollisionPairBitfield();
        _pendingVelocityImpulse = new Vector3[agentCapacity];
        _pendingPositionCorrection = new Vector3[agentCapacity];
        _pendingGrounded = new bool[agentCapacity];
        _pendingStumble = new bool[agentCapacity];
        _pendingImpactForce = new float[agentCapacity];
        _collisionEvents = new List<CollisionEvent>(SpatialHashConstants.MAX_COLLISION_PAIRS_PER_FRAME);
        
        // Pre-allocate event list capacity
        for (int i = 0; i < SpatialHashConstants.MAX_COLLISION_PAIRS_PER_FRAME; i++)
        {
            _collisionEvents.Add(default);
        }
    }
    
    // ================================================================
    // MAIN UPDATE
    // ================================================================
    
    /// <summary>
    /// Performs collision detection and response for all entities.
    /// 
    /// Called once per frame after Agent Movement and Ball Physics updates.
    /// Applies accumulated velocity and position changes and publishes per-agent response flags.
    /// 
    /// Performance: <0.5ms worst case (see Section 2.4)
    /// </summary>
    /// <param name="agents">Array of 22 agents with finalized positions</param>
    /// <param name="ball">Ball state (modified if agent-ball collision)</param>
    /// <param name="matchSeed">Match seed for deterministic RNG</param>
    /// <param name="frameNumber">Current frame number (for RNG seeding)</param>
    /// <param name="matchTime">Current match time (for event timestamps)</param>
    /// <param name="eventBuffer">Output buffer for collision events</param>
    /// <param name="knockdownOut">Per-agent knockdown flags</param>
    /// <param name="knockdownForceOut">Dimensionless force in [0,1] for each knockdown</param>
    /// <param name="stumbleOut">Per-agent stumble signals with knockdown priority</param>
    public void UpdateCollisions(
        Agent[] agents,
        ref BallState ball,
        ulong matchSeed,
        int frameNumber,
        float matchTime,
        ICollisionEventConsumer eventBuffer,
        bool[] knockdownOut, float[] knockdownForceOut, bool[] stumbleOut)
    {
        #if UNITY_EDITOR || DEVELOPMENT_BUILD
        using var _ = CollisionProfiler.UpdateMarker.Auto();
        #endif
        
        // Store agent references for team lookup
        _agentRefs = agents;
        
        // Initialize deterministic RNG for this frame
        _rng = new DeterministicRNG(matchSeed ^ (ulong)frameNumber);
        
        // Reset frame state
        _processedPairs.Clear();
        _collisionEventCount = 0;
        for (int id = 0; id < agents.Length; id++)
        {
            _pendingVelocityImpulse[id] = Vector3.zero;
            _pendingPositionCorrection[id] = Vector3.zero;
            _pendingGrounded[id] = false;
            _pendingStumble[id] = false;
            _pendingImpactForce[id] = 0f;
            knockdownOut[id] = false;
            knockdownForceOut[id] = 0f;
            stumbleOut[id] = false;
        }
        
        // Roll contact-onset state forward (FR-07, ERR-003-011). Runs once per executed pass only.
        _contactPairsPrevFrame = _contactPairsThisFrame;
        _contactPairsThisFrame.Clear();
        
        // ============================================================
        // PHASE 1: Populate spatial hash
        // ============================================================
        
        #if UNITY_EDITOR || DEVELOPMENT_BUILD
        using (CollisionProfiler.ClearMarker.Auto())
        #endif
        {
            _spatialHash.Clear();
        }
        
        #if UNITY_EDITOR || DEVELOPMENT_BUILD
        using (CollisionProfiler.InsertMarker.Auto())
        #endif
        {
            // Insert all agents
            for (int i = 0; i < agents.Length; i++)
            {
                var props = agents[i].PhysicalProperties;
                
                // Skip invalid positions
                if (HasInvalidValues(props.Position)) continue;
                
                _spatialHash.Insert(i, props.Position, props.HitboxRadius);
            }
            
            // Insert ball
            if (!HasInvalidValues(ball.Position))
            {
                _spatialHash.Insert(
                    SpatialHashConstants.BALL_ENTITY_ID, 
                    ball.Position, 
                    SpatialHashConstants.BALL_RADIUS);
            }
        }
        
        // ============================================================
        // PHASE 2 & 3: Broad phase query + Narrow phase detection
        // ============================================================
        
        #if UNITY_EDITOR || DEVELOPMENT_BUILD
        using (CollisionProfiler.BroadPhaseMarker.Auto())
        #endif
        {
            ProcessAllCollisionPairs(agents, ref ball, matchTime);
        }
        ApplyAccumulatedResponses(agents, knockdownOut, knockdownForceOut, stumbleOut);
        
        // ============================================================
        // PHASE 4: Publish events
        // ============================================================
        
        for (int i = 0; i < _collisionEventCount; i++)
        {
            eventBuffer?.OnCollisionEvent(_collisionEvents[i]);
        }
    }
    
    // ================================================================
    // COLLISION PAIR PROCESSING
    // ================================================================
    
    private void ProcessAllCollisionPairs(Agent[] agents, ref BallState ball, float matchTime)
    {
        int pairsProcessed = 0;
        
        for (int i = 0; i < agents.Length; i++)
        {
            var props_i = agents[i].PhysicalProperties;
            
            // Skip invalid agents
            if (HasInvalidValues(props_i.Position)) continue;
            
            // Query nearby entities
            var nearby = _spatialHash.Query(props_i.Position, props_i.HitboxRadius);
            
            foreach (int j in nearby)
            {
                // Skip self
                if (j == i) continue;
                
                // Enforce pair ordering (lower ID first) for deduplication
                int lowId = (j < i) ? j : i;
                int highId = (j < i) ? i : j;
                
                // Skip if already processed
                if (_processedPairs.IsSet(lowId, highId)) continue;
                _processedPairs.Set(lowId, highId);
                
                // ERR-003-004 (June 10, 2026): the safety valve counts CONFIRMED collisions
                // (Process* return true on narrow-phase confirmation), not broad-phase
                // candidates. Candidate iteration is already bounded by the 253-pair dedupe
                // bitfield, and clustered set pieces produce 100+ candidates -- the original
                // candidate-counted valve aborted the frame and silently dropped collision
                // response for the remaining roster.
                bool collisionConfirmed;
                if (j == SpatialHashConstants.BALL_ENTITY_ID)
                {
                    // Agent-ball collision
                    collisionConfirmed = ProcessAgentBallCollision(agents[i], i, ref ball, matchTime);
                }
                else
                {
                    // Agent-agent collision
                    collisionConfirmed = ProcessAgentAgentCollision(agents, i, j, matchTime);
                }

                if (collisionConfirmed &&
                    ++pairsProcessed >= SpatialHashConstants.MAX_COLLISION_PAIRS_PER_FRAME)
                {
                    #if UNITY_EDITOR || DEVELOPMENT_BUILD
                    Debug.LogWarning($"[Collision] MAX_COLLISION_PAIRS_PER_FRAME ({pairsProcessed}) reached");
                    #endif
                    return;
                }
            }
        }
    }
    
    // ================================================================
    // AGENT-AGENT COLLISION
    // ================================================================
    
    // ERR-003-004: returns true when the narrow phase confirmed a collision (feeds the valve)
    private bool ProcessAgentAgentCollision(Agent[] agents, int id1, int id2, float matchTime)
    {
        #if UNITY_EDITOR || DEVELOPMENT_BUILD
        using var _ = CollisionProfiler.NarrowPhaseMarker.Auto();
        #endif
        
        var props1 = agents[id1].PhysicalProperties;
        var props2 = agents[id2].PhysicalProperties;
        
        // Narrow phase: exact intersection test
        if (!CollisionDetection.CheckAgentAgentCollision(in props1, in props2, out var manifold))
        {
            return false; // No collision
        }
        
        // Two grounded agents do not interact. The pair is not recorded in the onset set on this
        // pass, so it emits a new onset on the next pass that processes it (FR-07, ERR-003-011).
        if (props1.IsGrounded && props2.IsGrounded)
        {
            return false;
        }
        
        manifold.Entity1ID = id1;
        manifold.Entity2ID = id2;
        
        // Determine if same team
        bool isSameTeam = CollisionFiltering.IsSameTeamCollision(
            agents[id1].TeamID, agents[id2].TeamID);
        
        // Calculate response
        #if UNITY_EDITOR || DEVELOPMENT_BUILD
        using (CollisionProfiler.ResponseMarker.Auto())
        #endif
        {
            var response = CollisionResponse.CalculateAgentAgentResponse(
                in props1, in props2, in manifold, isSameTeam, ref _rng);
            
            // Accumulate against the pre-pass snapshots. Write back after all pairs.
            AccumulateAgentResponse(id1, response.VelocityImpulse1, response.PositionCorrection1,
                response.TriggerGrounded1, response.TriggerStumble1, response.ImpactForce);
            AccumulateAgentResponse(id2, response.VelocityImpulse2, response.PositionCorrection2,
                response.TriggerGrounded2, response.TriggerStumble2, response.ImpactForce);

            // Package foul detection data
            ContactTypeClassifier.DetermineInstigatorAndVictim(
                in props1, in props2, manifold.Normal,
                out int instigatorIdx, out int victimIdx);
            
            int instigatorId = (instigatorIdx == 0) ? id1 : id2;
            int victimId = (instigatorIdx == 0) ? id2 : id1;
            
            // ERR-003-002 (June 10, 2026): manifold.Normal points props1 -> props2, but
            // ForceDirection and Classify are documented instigator -> victim. Flip when the
            // instigator is props2 -- the original unflipped form sign-inverted both surfaces
            // for half the pairs.
            Vector2 instigatorToVictim = (instigatorIdx == 0) ? manifold.Normal : -manifold.Normal;
            
            var foulData = new ContactForceData
            {
                ForceMagnitude = response.ImpactForce,
                ForceDirection = new Vector3(instigatorToVictim.x, instigatorToVictim.y, 0),
                Type = ContactTypeClassifier.Classify(
                    instigatorIdx == 0 ? in props1 : in props2,
                    instigatorIdx == 0 ? in props2 : in props1,
                    instigatorToVictim),
                InstigatorAgentID = instigatorId,
                VictimAgentID = victimId,
                VictimHasBall = false, // TODO: Query possession system
                InstigatorPlayingBall = false // TODO: Query tactical system
            };
            
            // Contact-onset event gate (FR-07, ERR-003-011). The response above runs on every executed
            // pass that processes this overlap (not on a frame with no pass, a both-grounded skip, or
            // a pair beyond the ceiling); the event is emitted only when the pair was not recorded on the
            // previous EXECUTED pass. A pair skipped (both grounded) or not reached (ceiling) on that
            // pass emits again even if it never separated; a frame with no pass changes nothing.
            int lo = id1 < id2 ? id1 : id2;
            int hi = id1 < id2 ? id2 : id1;
            bool wasInContact = _contactPairsPrevFrame.IsSet(lo, hi);
            _contactPairsThisFrame.Set(lo, hi);
            
            if (!wasInContact)
            {
                RecordCollisionEvent(matchTime, CollisionType.AGENT_AGENT, id1, id2,
                    new Vector3(manifold.ContactPoint.x, manifold.ContactPoint.y, 0),
                    response.ImpactForce, foulData);
            }
        }
        
        return true;
    }
    
    // ================================================================
    // AGENT-BALL COLLISION
    // ================================================================
    
    // ERR-003-004: returns true when the narrow phase confirmed agent-ball contact
    private bool ProcessAgentBallCollision(Agent agent, int agentId, ref BallState ball, float matchTime)
    {
        var props = agent.PhysicalProperties;
        
        // Narrow phase: exact intersection test
        if (!CollisionDetection.CheckAgentBallCollision(in props, in ball, out var contactPoint))
        {
            return false; // No collision
        }
        
        // Package collision data for Ball Physics
        var collisionData = new AgentBallCollisionData
        {
            ContactPoint = contactPoint,
            AgentPosition = props.Position, // ERR-003-009: agent centre, deflection-normal input
            AgentVelocity = props.Velocity,
            BodyPart = BodyPart.Torso, // Stage 0 simplification
            AgentID = agentId,
            TeamID = agent.TeamID,
            IsGoalkeeper = agent.IsGoalkeeper
        };
        
        // Callback to Ball Physics
        BallCollisionHandler.OnAgentCollision(ref ball, collisionData);
        
        // Record collision event (no foul data for agent-ball)
        RecordCollisionEvent(matchTime, CollisionType.AGENT_BALL, agentId,
            SpatialHashConstants.BALL_ENTITY_ID, contactPoint, 0f, default);
        
        return true;
    }
    
    // ================================================================
    // RESPONSE APPLICATION
    // ================================================================
    
    private void AccumulateAgentResponse(
        int id, Vector3 impulse, Vector3 correction,
        bool triggerGrounded, bool triggerStumble, float impactForce)
    {
        _pendingVelocityImpulse[id] += impulse;
        _pendingPositionCorrection[id] += correction;
        if (triggerGrounded)
        {
            _pendingGrounded[id] = true;
            _pendingImpactForce[id] = Mathf.Max(_pendingImpactForce[id], impactForce);
        }
        else if (triggerStumble && !_pendingGrounded[id])
        {
            _pendingStumble[id] = true;
        }
    }

    // Immediately after the pair loop, apply each agent's accumulated velocity
    // and position deltas and publish the per-agent flags into the output arrays.
    private void ApplyAccumulatedResponses(
        Agent[] agents, bool[] knockdownOut, float[] knockdownForceOut, bool[] stumbleOut)
    {
        for (int id = 0; id < agents.Length; id++)
        {
            if (_pendingVelocityImpulse[id].sqrMagnitude > 0.0001f)
            {
                agents[id].ApplyVelocityImpulse(_pendingVelocityImpulse[id]);
            }
            if (_pendingPositionCorrection[id].sqrMagnitude > 0.0001f)
            {
                agents[id].ApplyPositionCorrection(_pendingPositionCorrection[id]);
            }

            knockdownOut[id] = _pendingGrounded[id];
            knockdownForceOut[id] = _pendingGrounded[id]
                ? Mathf.Clamp01(_pendingImpactForce[id] / CollisionPhysicsConstants.MaxCollisionForceRef)
                : 0f;
            stumbleOut[id] = !_pendingGrounded[id] && _pendingStumble[id];
        }
    }

    // ================================================================
    // EVENT RECORDING
    // ================================================================
    
    private void RecordCollisionEvent(
        float matchTime,
        CollisionType type,
        int entity1Id,
        int entity2Id,
        Vector3 contactPoint,
        float impactForce,
        ContactForceData foulData)
    {
        if (_collisionEventCount >= SpatialHashConstants.MAX_COLLISION_PAIRS_PER_FRAME)
        {
            return; // Event buffer full
        }
        
        _collisionEvents[_collisionEventCount++] = new CollisionEvent
        {
            MatchTime = matchTime,
            Type = type,
            Entity1ID = entity1Id,
            Entity2ID = entity2Id,
            ContactPoint = contactPoint,
            ImpactForce = impactForce,
            FoulData = foulData
        };
    }
    
    // ================================================================
    // VALIDATION
    // ================================================================
    
    private static bool HasInvalidValues(Vector3 position)
    {
        return float.IsNaN(position.x) || float.IsInfinity(position.x) ||
               float.IsNaN(position.y) || float.IsInfinity(position.y) ||
               float.IsNaN(position.z) || float.IsInfinity(position.z);
    }
}
```

**Stage 0 handoff (ERR-003-012).** The pseudocode above isolates response accumulation.
Production `CollisionSystem.UpdateCollisions` reads pre-pass snapshots and writes the accumulated
velocity and position deltas to the live agent states. It clears the three output arrays on each
executed pass. The force numerator is the strongest **knockdown-producing** impact for that
agent in the pass, measured in newtons and at least zero. Divide by the positive reference
`MaxCollisionForceRef` [DERIVED], the sum of `FallForceBase`,
`AttributeMax × FallForcePerStrength` and `FallProbabilityRange`, then clamp to [0, 1].
With the default 2,000 N reference, knockdown-producing impacts of 1,200 N and 1,500 N
deliver 0.75. A knockdown at 2,400 N delivers 1.0.

MatchEngine B4 passes the Resolve(N) knockdown arrays to eligible Agent Movement recipients
during Physics(N+1). Knockdown enters `GROUNDED` with reason `COLLISION`. Agent Movement
caches entry force and computes recovery using Strength and Balance under
[Spec #2 §3.1.5](../agent-movement/section-3-1-part-3.md#315-state-transition-logic).
MatchEngine uses `stumbleOut` as scratch. The movement state machine continues to evaluate
turn-induced stumbling.

A keeper-handling whistle clears all three output arrays in `FinishKeeperWhistle`.
When a pending whistle skips the collision pass, Physics in that tick has already consumed
the preceding pass's outputs. The clear prevents their delivery on the following tick.
A whistle after an executed collision pass clears that pass's outputs before any delivery.
At full time, Physics returns before the movement update.

### 3.4.2 Collision Event Interface

```csharp
/// <summary>
/// Interface for systems that consume collision events.
/// Implemented by Event System (Spec #17), statistics tracker, replay system.
/// </summary>
public interface ICollisionEventConsumer
{
    void OnCollisionEvent(CollisionEvent evt);
}

/// <summary>
/// Collision event record for replay, statistics, and foul detection.
/// </summary>
public struct CollisionEvent
{
    /// <summary>Match time when collision occurred (seconds from kickoff).</summary>
    public float MatchTime;
    
    /// <summary>Type of collision.</summary>
    public CollisionType Type;
    
    /// <summary>First entity ID (lower ID by convention).</summary>
    public int Entity1ID;
    
    /// <summary>Second entity ID (higher ID, or BALL_ENTITY_ID).</summary>
    public int Entity2ID;
    
    /// <summary>Contact point in world coordinates.</summary>
    public Vector3 ContactPoint;
    
    /// <summary>Impact force in Newtons (agent-agent only).</summary>
    public float ImpactForce;
    
    /// <summary>Foul detection data (agent-agent only).</summary>
    public ContactForceData FoulData;
}

/// <summary>
/// Collision type enumeration.
/// </summary>
public enum CollisionType
{
    /// <summary>Two agents collided.</summary>
    AGENT_AGENT,
    
    /// <summary>Agent contacted the ball.</summary>
    AGENT_BALL,
    
    /// <summary>Goalkeeper-specific collision (Stage 1+).</summary>
    AGENT_GOALKEEPER,
    
    /// <summary>Aerial duel collision (Stage 1+).</summary>
    AERIAL_DUEL
}
```

### 3.4.3 Ball Collision Handler

```csharp
/// <summary>
/// Static handler for ball collision callbacks.
/// Routes collision data to Ball Physics for deflection calculation.
/// 
/// Note: This is a stub interface. Full implementation is in Ball Physics (Spec #1).
/// The collision system only calls this; it does not modify ball state directly.
/// </summary>
public static class BallCollisionHandler
{
    /// <summary>
    /// Callback when agent contacts ball.
    /// Ball Physics handles deflection based on body part coefficients.
    /// </summary>
    public static void OnAgentCollision(ref BallState ball, AgentBallCollisionData data)
    {
        // ERR-003-007 (July 27, 2026): the deferred entry point is chosen and LIVE —
        // BallCollision.ApplyAgentDeflection(ref ball, data.AgentPosition, data.BodyPart)
        // (Ball Physics #1 §3.1.10.1; BodyPartCoefficients gains its first consumer).
        // This handler owns the DETECTION-side gates (shot-outcome design KD-6):
        //   * a Controlled ball is possession, not a deflection — no call;
        //   * ball speed below AgentDeflection.MinBallSpeedMps [GT] is left to the
        //     first-touch control model (#4) — no call;
        // Ball Physics owns the RESPONSE-side gates (separating contact and degenerate
        // normal are no-ops — the stateless self-block guard) and the reflection +
        // body-part retention model. Agent-velocity momentum transfer (the item-3 sketch
        // below) remains a Stage-1 refinement: agent speeds are second-order against the
        // gated ball speeds.
        //
        // Original deflection sketch (items 1/2/4 realised; 3 deferred):
        //   1. Get body part coefficients (speed retention, spin retention)
        //   2. Calculate deflection normal (from contact geometry)
        //   3. Apply momentum transfer (agent velocity → ball velocity)   [Stage 1]
        //   4. Update ball spin based on contact angle
    }
}
```

---

## Section 3 Summary

| Subsection | Key Content |
|------------|-------------|
| **3.1 Spatial Partitioning** | Grid-based spatial hash (1.0m cells, 106Ã—69 grid); O(N) insert, O(1) query |
| **3.2 Collision Detection** | Circle-circle (agent-agent), circle-sphere (agent-ball); XY plane projection |
| **3.3 Collision Response** | Impulse-based momentum transfer; fall/stumble thresholds; deterministic RNG |
| **3.4 Game Loop Integration** | CollisionSystem class; event publishing; Ball Physics callback |

### Known Limitations (Stage 0)

| Limitation | Impact | Resolution Target |
|------------|--------|-------------------|
| **Body part always TORSO** | All agent-ball contacts treated as torso contact | Stage 1: Height-based body part detection |
| **VictimHasBall always false** | Foul detection lacks possession context | Stage 1: Integration with possession system |
| **InstigatorPlayingBall always false** | Cannot determine if contact was ball-directed | Stage 1: Integration with tactical intent system |
| **Contact type classification simplified** | Uses velocity heuristics without facing direction | Stage 1: Add facing direction to classification |

---

## Cross-Reference Verification

| Reference | Verified | Notes |
|-----------|----------|-------|
| Agent Movement Â§3.5.4 (AgentPhysicalProperties) | âœ“ | All fields consumed correctly |
| Agent Movement Â§3.5.4.2 (Mass formula: 72.5â€“100 kg) | âœ“ | Used in impulse calculation |
| Agent Movement Â§3.5.4.3 (HitboxRadius formula: 0.35â€“0.50m) | âœ“ | Used in cell size derivation |
| Agent Movement Â§3.1.2 (GROUNDED/STUMBLING states) | âœ“ | Next-Physics knockdown handoff under ERR-003-012 |
| Ball Physics Â§3.1.10.1 (BodyPart enum, OnCollision) | âœ“ | Interface matches |
| Ball Physics Â§3.1.1 (Coordinate system) | âœ“ | Origin, axes consistent |
| Master Vol 1 Â§1.3 (Determinism) | âœ“ | Deterministic RNG implemented |

---

### Revision history

| Date | ERR | Change |
|---|---|---|
| 2026-12-17 | ERR-003-012 | Specify the accumulated outputs, strongest knockdown force and Resolve-to-Physics handoff, including keeper-whistle clearing. |
| 2026-12-14 | ERR-003-011 amendment 3 | The onset-gate comment scopes the response to overlaps processed in an executed pass, matching FR-07 as narrowed by amendment 2. |
| 2026-12-12 (later) | ERR-003-011 amendment | Onset is defined over executed passes. The pseudocode gains the both-grounded skip that production has (`CollisionSystem.ProcessAgentAgent`) and comments on when a still-overlapping pair re-emits. |
| 2026-12-12 | ERR-003-011 | §3.4.1 pseudocode gains the contact-onset event gate and the two pair bitfields that FR-07 now specifies, matching `CollisionSystem.ProcessAgentAgent`. The response pseudocode is unchanged. |

---

**End of Section 3**

**Page Count:** ~18 pages  
**Next Section:** Section 4 â€” Data Structures (comprehensive struct definitions)
