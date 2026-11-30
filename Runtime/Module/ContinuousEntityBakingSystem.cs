// SPDX-License-Identifier: Apache-2.0
// © 2023-2026 Depra <n.melnikov@depra.org>

using Depra.Ecs.QoL;
#if ENABLE_IL2CPP
using Unity.IL2CPP.CompilerServices;
#endif

namespace Depra.Ecs.Hybrid
{
#if ENABLE_IL2CPP
	[Il2CppSetOption(Option.NullChecks, false)]
	[Il2CppSetOption(Option.ArrayBoundsChecks, false)]
#endif
	public sealed class ContinuousEntityBakingSystem : IPreInitializationSystem, IExecutionSystem
	{
		private World _world;
		private EntityQuery _entities;
		private ComponentPool<BakingEntityRef> _bakingEntities;

		void IPreInitializationSystem.PreInitialize(IWorldGroup worlds)
		{
			_world = worlds.Default;
			_entities = new EntityQuery(typeof(BakingEntityRef));
			_entities.Initialize(_world);
			_bakingEntities = _world.Pool<BakingEntityRef>();
		}

		void IExecutionSystem.Execute()
		{
			foreach (var entity in _entities)
			{
				var authoringEntity = _bakingEntities[entity].Value;
				if (authoringEntity)
				{
					AuthoringEntity.Backer.Bake(authoringEntity, _world);
				}

				_world.DeleteEntity(entity);
			}
		}
	}
}