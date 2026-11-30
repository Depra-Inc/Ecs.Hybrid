// SPDX-License-Identifier: Apache-2.0
// © 2023-2026 Depra <n.melnikov@depra.org>

using Depra.Ecs.Hybrid.Internal;
using UnityEngine.Pool;
#if ENABLE_IL2CPP
using Unity.IL2CPP.CompilerServices;
#endif

namespace Depra.Ecs.Hybrid
{
#if ENABLE_IL2CPP
	[Il2CppSetOption(Option.NullChecks, false)]
	[Il2CppSetOption(Option.ArrayBoundsChecks, false)]
#endif
	public sealed class InitialBehaviourBakingSystem : IInitializationSystem
	{
		void IInitializationSystem.Initialize(IWorldGroup worlds)
		{
			using var authoringBehavioursScope = ListPool<AuthoringBehaviour>.Get(out var authoringBehaviours);
			SceneUtility.FindOnActiveScene(authoringBehaviours);
			for (int index = 0, count = authoringBehaviours.Count; index < count; index++)
			{
				var authoringBehaviour = authoringBehaviours[index];
				((IAuthoring)authoringBehaviour)
					.CreateBaker()
					.Bake(authoringBehaviour, string.IsNullOrEmpty(authoringBehaviour.WorldName)
						? worlds.Default
						: worlds.Select(authoringBehaviour.WorldName));
			}
		}
	}
}