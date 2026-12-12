using System;
using System.Collections;
using System.Collections.Generic;

namespace M320.Core.Inventories
{
    public class InstanceSlot<TDefinition, TInstance> : IInstanceSlot<TDefinition, TInstance>
        where TInstance : class, IInstance<TDefinition>
        where TDefinition : class, IDefinition
    {
        private TInstance[] _instances = Array.Empty<TInstance>();

        #region Properties

        public TDefinition Definition { get; private set; }

        public int CurrentStack { get; private set; }
        public int MaxStack => _instances.Length;

        public bool IsEmpty => CurrentStack == 0;
        public bool IsFull => !IsEmpty && CurrentStack == MaxStack;

        public int Count => CurrentStack;

        #endregion

        public TInstance this[int index] => GetInstanceAt(index);

        #region Events

        public event Action<TInstance> InstanceAdded;
        public event Action<TInstance, int> InstanceRemoved;

        #endregion

        public bool Add(TInstance instance)
        {
            if (instance == null) return false;
            if (instance.Definition == null) return false;
            if (IsFull) return false;
            if (Definition != null && instance.Definition != Definition) return false;
            if (Contains(instance)) return false;

            if (IsEmpty)
            {
                int maxStack = instance.Definition.MaxStack;
                if (maxStack <= 0) return false;

                Array.Resize(ref _instances, maxStack);
                Definition = instance.Definition;
            }

            _instances[CurrentStack++] = instance;

            InstanceAdded?.Invoke(instance);

            return true;
        }

        public bool Contains(TInstance instance)
        {
            return Array.IndexOf(_instances, instance, 0, CurrentStack) >= 0;
        }

        #region Remove At

        public bool RemoveAt(int index, out TInstance instance)
        {
            if (!TryGetInstanceAt(index, out instance)) return false;

            RemoveAt_Internal(index);

            return true;
        }
        public bool RemoveAt(int index)
        {
            if (!IsWithin(index)) return false;

            RemoveAt_Internal(index);

            return true;
        }
        private void RemoveAt_Internal(int index)
        {
            var removed = _instances[index];

            Array.Copy(_instances, index + 1, _instances, index, CurrentStack - index - 1);

            _instances[--CurrentStack] = default;

            if (CurrentStack == 0)
            {
                Definition = default;
                _instances = Array.Empty<TInstance>();
            }

            InstanceRemoved?.Invoke(removed, index);
        }

        #endregion

        #region Get Instance

        public TInstance GetInstanceAt(int index)
        {
            ThrowIfNotWithin(index);

            return _instances[index];
        }
        public bool TryGetInstanceAt(int index, out TInstance instance)
        {
            if (IsWithin(index)) 
            {
                instance = _instances[index];
                return true;
            }

            instance = default;
            return false;
        }

        #endregion

        #region Within

        private void ThrowIfNotWithin(int index)
        {
            if (IsWithin(index)) return;

            throw new ArgumentOutOfRangeException(
                nameof(index),
                index,
                $"Index must be non-negative and less than {CurrentStack}.");
        }
        private bool IsWithin(int index)
        {
            return index >= 0 && index < CurrentStack;
        }

        #endregion

        #region Get Enumerator

        public IEnumerator<TInstance> GetEnumerator()
        {
            for (int i = 0; i < CurrentStack; i++)
            {
                yield return _instances[i];
            }
        }
        IEnumerator IEnumerable.GetEnumerator()
        {
            return GetEnumerator();
        }

        #endregion
    }
}
