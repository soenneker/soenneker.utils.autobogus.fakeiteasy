using Soenneker.Reflection.Cache.Types;
using Soenneker.Utils.AutoBogus.Context;

namespace Soenneker.Utils.AutoBogus.FakeItEasy;

/// <summary>
/// An AutoFakerBinder for interfaces and abstract objects using FakeItEasy
/// </summary>
public class FakeItEasyAutoFakerBinder : AutoFakerBinder
{
    /// <summary>
    /// Creates instance.
    /// </summary>
    /// <typeparam name="TType">The TType type.</typeparam>
    /// <param name="context">The context.</param>
    /// <param name="cachedType">The cached type.</param>
    /// <returns>The result of the operation.</returns>
    [global::System.Diagnostics.CodeAnalysis.RequiresDynamicCode("Runtime reflection can require generic instantiations unavailable with Native AOT. Use statically registered types and delegates instead.")]
    [global::System.Diagnostics.CodeAnalysis.RequiresUnreferencedCode("Runtime reflection requires members that trimming may remove. Use statically registered metadata instead.")]
    public override TType? CreateInstance<TType>(AutoFakerContext context, CachedType cachedType) where TType : default
    {
        if (cachedType.IsInterface || cachedType.IsAbstract)
            return (TType)global::FakeItEasy.Sdk.Create.Fake(cachedType.Type!);

        return base.CreateInstance<TType>(context, cachedType);
    }
}