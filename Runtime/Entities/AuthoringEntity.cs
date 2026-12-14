// SPDX-License-Identifier: Apache-2.0
// © 2023-2026 Depra <n.melnikov@depra.org>

using System;
using System.Runtime.CompilerServices;
using Depra.Ecs.Hybrid.Internal;
using Depra.Ecs.QoL;
using Depra.Ecs.Unity;
using UnityEngine;
using UnityEngine.Pool;
using static Depra.Ecs.Hybrid.RuntimeSceneBakeModule;
#if ENABLE_IL2CPP
using Unity.IL2CPP.CompilerServices;
#endif

namespace Depra.Ecs.Hybrid
{
	[DisallowMultipleComponent]
#if ENABLE_IL2CPP
	[Il2CppSetOption(Option.NullChecks, false)]
	[Il2CppSetOption(Option.ArrayBoundsChecks, false)]
#endif
	[AddComponentMenu(MENU_PATH + "Authoring Entity", DEFAULT_ORDER)]
	public sealed class AuthoringEntity : MonoBehaviour, IAuthoringEntity
	{
		[SerializeField] internal DestructionMode _destructionMode;

		private bool _processed;
		private PackedEntityWithWorld _entity = PackedEntityWithWorld.NULL;

		private void OnEnable()
		{
			if (!UnityWorlds.Connected || IsBaked)
			{
				return;
			}

			var world = UnityWorlds.Default;
			var entity = world.CreateEntity();
			world.Pool<BakingEntityRef>().Allocate(entity).Value = this;
		}

		private bool IsBaked => _processed && _entity.Unpack(out _, out _);

		public bool Unpack(out World world, out Entity entity) => _entity.Unpack(out world, out entity);

		IBaker IAuthoring.CreateBaker() => new Backer(this);

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		private void FinalizeConversion()
		{
			_processed = true;
			switch (_destructionMode)
			{
				case DestructionMode.NONE:
					break;
				case DestructionMode.DESTROY_OBJECT:
					Destroy(gameObject);
					break;
				case DestructionMode.DESTROY_COMPONENT:
					Destroy(this);
					break;
				default:
					throw new ArgumentOutOfRangeException();
			}
		}

#if ENABLE_IL2CPP
		[Il2CppSetOption(Option.NullChecks, false)]
		[Il2CppSetOption(Option.ArrayBoundsChecks, false)]
#endif
		internal readonly struct Backer : IBaker
		{
			public static void Bake(AuthoringEntity component, World world)
			{
				if (!component.IsBaked)
				{
					Bake(component, world, world.CreateEntity());
				}
			}

			public static void Bake(AuthoringEntity component, World world, Entity entity)
			{
				if (component.IsBaked)
				{
					return;
				}

				component._entity = world.PackEntityWithWorld(entity);
				using var nestedScope = ListPool<IAuthoring>.Get(out var nested);
				component.GetComponents(nested);
				for (int index = 0, count = nested.Count; index < count; index++)
				{
					var element = nested[index];
					if (ReferenceEquals(element, component))
					{
						continue;
					}

					element.CreateBaker().Bake(component, world);
					if (component._destructionMode == DestructionMode.DESTROY_COMPONENT)
					{
						Destroy((Component)element);
					}
				}

				component.FinalizeConversion();
			}

			private readonly AuthoringEntity _component;

			[MethodImpl(MethodImplOptions.AggressiveInlining)]
			public Backer(AuthoringEntity component) => _component = component;

			[MethodImpl(MethodImplOptions.AggressiveInlining)]
			void IBaker.Bake(IAuthoring authoring, World world) => Bake(_component, world);
		}
	}
}