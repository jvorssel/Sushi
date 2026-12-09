namespace Sushi.Enum;

/// <summary>
///     The kind of declaration that is generated for each converted model.
///     Only the TypeScript converter supports <see cref="Interface" />; ECMAScript always emits classes.
/// </summary>
public enum ScriptOutputKind
{
    /// <summary>
    ///     Emit a class with default values and a constructor that accepts a partial object.
    /// </summary>
    Class,

    /// <summary>
    ///     Emit an <c>export interface</c> that only describes the shape of the model:
    ///     no default values, no constructor and no static members.
    /// </summary>
    Interface
}
