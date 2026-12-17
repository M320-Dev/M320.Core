using M320.Core.Delegates;
using System.Collections.Generic;

namespace M320.Core.Stats
{
    public sealed class StatInt : Stat
    {
        new public int Base => (int)base.Base;

        new public event ChangeHandler<int> ValueRecaluated;

        #region Constructors

        public StatInt(int baseValue, params StatModifier[] modifiers) : base(baseValue, modifiers) 
        {
            Subscribe();
        }
        public StatInt(int baseValue, IEnumerable<StatModifier> modifiers) : base(baseValue, modifiers) 
        {
            Subscribe();
        }
        public StatInt(int baseValue) : base(baseValue) 
        {
            Subscribe();
        }

        private void Subscribe() 
        {
            base.ValueRecaluated += (p, c) => ValueRecaluated?.Invoke((int)p, (int)c);
        }

        #endregion

        new public int Value => (int)base.Value;

        public static implicit operator StatInt(int baseValue) => new(baseValue);
    }
}
