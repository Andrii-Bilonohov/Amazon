using System.Reflection;

namespace Application;

/// <summary>Маркер збірки для реєстрації MediatR та валідаторів в Infrastructure.</summary>
public static class AssemblyReference
{
    public static readonly Assembly Assembly = typeof(AssemblyReference).Assembly;
}
