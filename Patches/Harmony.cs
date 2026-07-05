using System;
using System.Reflection;

namespace US.Patches
{
    internal class Harmony
    {
        private string gUID;

        public Harmony(string gUID)
        {
            this.gUID = gUID;
        }

        internal void PatchAll(Assembly assembly)
        {
            throw new NotImplementedException();
        }
    }
}