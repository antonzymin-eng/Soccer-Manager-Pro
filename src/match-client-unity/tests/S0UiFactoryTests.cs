// File:     src/match-client-unity/tests/S0UiFactoryTests.cs
// Created:  2026-12-29
// Modified: 2026-12-31 (rating stars)
// Modified (prior): 2026-12-29
// Author:   —
// Spec:     S0 binding contracts §3, Code Standards #20
// Purpose:  Lock the release of the sprites the factory draws: a text-size change rebuilds the client, and Unity keeps
//           these sprites through the scene reload (PR #607 review).

using System.Collections.Generic;
using System.Linq;

using NUnit.Framework;
using UnityEngine;
using UnityEngine.UI;

namespace TacticalDirector.MatchClientUnity.Tests
{
    /// <summary>Counts the generated sprites and textures that outlive a factory.</summary>
    public sealed class S0UiFactoryTests
    {
        private GameObject _root;

        /// <summary>Removes the nodes built by a test.</summary>
        [TearDown]
        public void TearDown() => Object.DestroyImmediate(_root);

        /// <summary>Every sprite kind and its texture is destroyed, and the factory can draw them again.</summary>
        [Test]
        public void ReleaseSpritesDestroysEverySpriteAndTexture()
        {
            _root = new GameObject("Root", typeof(RectTransform));
            var ui = new S0UiFactory(Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf"), 1f);
            List<Object> drawn = DrawAll(ui);
            Assert.That(drawn.Count, Is.EqualTo(12), "Six sprites, each with its own texture");
            Assert.That(drawn.All(item => item != null), Is.True);

            ui.ReleaseSprites();
            Assert.That(drawn.Count(item => item != null), Is.EqualTo(0), "Sprites and textures left behind");

            List<Object> again = DrawAll(ui);
            Assert.That(again.All(item => item != null), Is.True, "A released sprite is drawn again, not reused.");
            ui.ReleaseSprites();
            ui.ReleaseSprites();
            Assert.That(again.Count(item => item != null), Is.EqualTo(0));
        }

        // The emblem ring, both player circles, both borders and the rating stars.
        private List<Object> DrawAll(S0UiFactory ui)
        {
            ui.Ring(Node(ui), Color.white, 64);
            ui.Circle(Node(ui), Color.white, false);
            ui.Circle(Node(ui), Color.white, true);
            ui.Border(Node(ui), Color.white, false);
            ui.Border(Node(ui), Color.white, true);
            ui.Stars(_root.transform, out _);
            var items = new HashSet<Object>();
            foreach (Image image in _root.GetComponentsInChildren<Image>(true))
            {
                if (image.sprite == null)
                    continue;
                items.Add(image.sprite);
                items.Add(image.sprite.texture);
            }

            return items.ToList();
        }

        private RectTransform Node(S0UiFactory ui) => ui.Node("Node", _root.transform);
    }
}
#region VersionHistory
// | Version | Date       | Author | Notes |
// | 1.0     | 2026-12-29 | —      | PR #607 fourth review: generated sprites and textures are released. |
// | 1.1 | 2026-12-31 | — | The rating stars are released too. |
#endregion
