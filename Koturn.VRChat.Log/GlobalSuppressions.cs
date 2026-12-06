// This file is used by Code Analysis to maintain SuppressMessage
// attributes that are applied to this project.
// Project-level suppressions either have no target or are given
// a specific target and scoped to a namespace, type, member, etc.

using System.Diagnostics.CodeAnalysis;

[assembly: SuppressMessage("Style", "IDE0056:Use index operator", Justification = "To support .NET Framework 4.8.1 and .NET Standard 2.0.")]
[assembly: SuppressMessage("Style", "IDE0057:Use range operator", Justification = "To support .NET Framework 4.8.1 and .NET Standard 2.0.")]
[assembly: SuppressMessage("Style", "IDE0063:Use simple 'using' statement", Justification = "using declaration may cause holding onto more resources than necessary when adding code.")]
#if !NET6_0_OR_GREATER
[assembly: SuppressMessage("Style", "IDE0071:Simplify interpolation", Justification = "In older versions of .NET, using value types in string interpolation results in code generation that performs boxing.")]
#endif  // !NET6_0_OR_GREATER
