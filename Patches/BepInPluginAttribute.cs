using System;

namespace US.Patches
{
    internal class BepInPluginAttribute : Attribute
    {
        private string gUID;
        private string name;
        private string version;

        public BepInPluginAttribute(string gUID, string name, string version)
        {
            this.gUID = gUID;
            this.name = name;
            this.version = version;
        }
    }
}