// SPDX-License-Identifier: Apache-2.0
// © 2023-2025 Nikolay Melnikov <n.melnikov@depra.org>

using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Pool;
using UnityEngine.SceneManagement;

namespace Depra.Ecs.Hybrid.Internal
{
	internal static class SceneUtility
	{
		public static void FindOnActiveScene<T>(List<T> results, bool includeInactive = false)
		{
			var activeScene = SceneManager.GetActiveScene();
			if (!activeScene.IsValid())
			{
#if ECS_DEBUG
				Debug.LogWarning("No valid active scene found.");
#endif
				return;
			}

			using var rootsScope = ListPool<GameObject>.Get(out var roots);
			using var bufferScope = ListPool<T>.Get(out var buffer);
			activeScene.GetRootGameObjects(roots);
			for (int index = 0, count = roots.Count; index < count; index++)
			{
				roots[index].GetComponentsInChildren(includeInactive, buffer);
				results.AddRange(buffer);
			}

			results.Reverse();
		}
	}
}
