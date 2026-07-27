using System;

namespace SJR.NeoVeldrid.ShadersSourceGenerator;

public static class SJRNeoVeldridShadersSourceGenerator
{
    [AttributeUsage(AttributeTargets.Class, AllowMultiple = false)]
    public sealed class LocationAttribute : Attribute
    {
        public LocationAttribute(string location)
        {

        }
    }

    [AttributeUsage(AttributeTargets.Class, AllowMultiple = false)]
    public sealed class ShaderInputNamePatternAttribute : Attribute
    {
        public ShaderInputNamePatternAttribute(string pattern)
        {

        }
    }

    [AttributeUsage(AttributeTargets.Class, AllowMultiple = false)]
    public sealed class StructNamePatternAttribute : Attribute
    {
        public StructNamePatternAttribute(string pattern)
        {

        }
    }

}
