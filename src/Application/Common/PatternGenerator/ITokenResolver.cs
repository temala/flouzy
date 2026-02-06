using ERP.Application.Common.PatternGenerator;

namespace ERP.Application.Common.InvoiceIdPatternGenerator;

public interface ITokenResolver
{
    ITokenResolver? Next { get; }
    Token Token { get; }
    ITokenResolver SetNext(ITokenResolver resolver);
    string Resolve(string pattern, ITokenResolverContext context);
}
public interface IIdPatternTokenResolver : ITokenResolver { }

public interface IMessageTemplateTokenResolver : ITokenResolver { }

public interface ITokenResolverContext { }