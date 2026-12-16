#if !NET11_0_OR_GREATER
// The C# 15 closed records and unions in this assembly need these types, which .NET 11 has.
// They are compiled only when building for .NET 10, as the Linux server zips are; see Directory.Build.props.
// They are public so that the assemblies using ClockEvent and ClockFollowing can compile against them too.
#pragma warning disable CA1019, CA1040, CA1813, CA1819, IDE0130

namespace System.Runtime.CompilerServices;

/// <summary>Stand-in for the .NET 11 type that marks a union type.</summary>
public interface IUnion
{
    /// <summary>The value of the union's case.</summary>
    object? Value { get; }
}

/// <summary>Stand-in for the .NET 11 attribute on a union type.</summary>
[AttributeUsage(AttributeTargets.Class | AttributeTargets.Struct, AllowMultiple = false, Inherited = false)]
public sealed class UnionAttribute : Attribute;

/// <summary>Stand-in for the .NET 11 attribute on a closed type.</summary>
[AttributeUsage(AttributeTargets.Class, Inherited = false)]
public sealed class IsClosedTypeAttribute : Attribute
{
    /// <summary>The types derived from the closed type.</summary>
    public Type[] DerivedTypes { get; set; } = [];
}
#endif
