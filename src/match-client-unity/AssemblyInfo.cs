// File:     src/match-client-unity/AssemblyInfo.cs
// Created:  2026-12-28
// Modified: 2026-12-28
// Author:   —
// Spec:     Code Standards #20
// Purpose:  Grants the Unity-only EditMode tests the internal S0 label factory and renderer.

using System.Runtime.CompilerServices;

[assembly: InternalsVisibleTo("TacticalDirector.MatchClientUnity.Tests")]

#region VersionHistory
// | Version | Date       | Author | Notes |
// | 1.0     | 2026-12-28 | —      | Access for the S0Text regression tests (PR #605 review). |
#endregion
