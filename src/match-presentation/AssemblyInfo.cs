// File:     src/match-presentation/AssemblyInfo.cs
// Created:  2026-12-23
// Modified: 2026-12-23
// Author:   —
// Spec:     Match Presentation Depth #48, Code Standards #20
// Purpose:  Assembly-level attributes. Lets the test assembly drive the mapper's emit gate and the
//           shared input gates directly.

using System.Runtime.CompilerServices;

[assembly: InternalsVisibleTo("TacticalDirector.MatchPresentation.Tests")]

#region VersionHistory
// | Version | Date       | Author | Notes                                                          |
// | 1.0     | 2026-12-23 | —      | Initial creation (#48 T0).                                     |
#endregion
