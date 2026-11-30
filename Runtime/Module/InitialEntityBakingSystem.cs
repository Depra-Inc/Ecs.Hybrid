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
	public sealed class InitialEntityBakingSystem : IPreInitializationSystem
	{
		void IPreInitializationSystem.PreInitialize(IWorldGroup worlds)
		{
			var world = worlds.Default;
			using var authoringEntitiesScope = ListPool<IAuthoringEntity>.Get(out var authoringEntities);
			SceneUtility.FindOnActiveScene(authoringEntities);
			for (int index = 0, count = authoringEntities.Count; index < count; index++)
			{
				var authoringEntity = authoringEntities[index];
				authoringEntity.CreateBaker().Bake(authoringEntity, world);
			}
		}
	}
}