// File:     src/client-app/tests/S0ScreenLayoutTests.cs
// Created:  2026-10-08
// Modified: 2026-12-28 (marker size rule replaces label placement)
// Modified (prior): 2026-10-08
// Author:   —
// Spec:     S0 binding contracts §3, p5b-real-client-acceptance §20 J-08, Code Standards #20
// Purpose:  Check the player-marker size rule independently of Unity font/render binding.

using System;
using NUnit.Framework;

namespace TacticalDirector.ClientApp.Tests
{
    [TestFixture]
    public sealed class S0ScreenLayoutTests
    {
        [TestCase(12f, 26f, 26f, true)]
        [TestCase(6.6f, 52f, 23.1f, true)]
        [TestCase(8f, 28f, 28f, true)]
        [TestCase(6.2f, 26f, 21.7f, false)]
        [TestCase(3f, 26f, 10.5f, false)]
        public void MarkersFollowTheTextSizeUpToThePitchLimitAndDropNumbersTogether(float pixelsPerMetre, float wanted, float expected, bool numbers)
        {
            Assert.AreEqual(expected, S0ScreenLayout.MarkerDiameter(pixelsPerMetre, wanted, 22f, 3.5f, out bool shows), 1e-3f);
            Assert.AreEqual(numbers, shows);
        }

        [TestCase(0f, 26f, 22f, 3.5f)]
        [TestCase(9f, float.NaN, 22f, 3.5f)]
        [TestCase(9f, 26f, -1f, 3.5f)]
        [TestCase(9f, 26f, 22f, float.PositiveInfinity)]
        public void UnmeasuredSizesAreRejected(float pixelsPerMetre, float wanted, float readable, float maximumMetres)
            => Assert.Throws<ArgumentOutOfRangeException>(() => S0ScreenLayout.MarkerDiameter(pixelsPerMetre, wanted, readable, maximumMetres, out _));
    }
}
#region VersionHistory
// | Version | Date       | Author | Notes |
// | 1.0     | 2026-10-08 | —      | Measured reflow, dense labels, identity-preserving bounds and refusal to truncate. |
// | 1.1     | 2026-10-08 | —      | Unready/crowded capacity results and full scaled grid on a grown scroll surface. |
// | 2.0     | 2026-12-28 | —      | One marker size rule; the placement cases went with the code. |
#endregion
