using ERP.Application.Common.PatternGenerator;
using ERP.Application.Common.PatternGenerator.PatternGeneratorResource;
using Microsoft.Extensions.DependencyInjection;

namespace ERP.Application.Common.InvoiceIdPatternGenerator;

public class RequiredTokensKeys
{
    public const string CounterToken = "{{counter}}";
}

public class YearTokenResolver : TokenResolverBase, IIdPatternTokenResolver,IMessageTemplateTokenResolver
{
    public YearTokenResolver() : base(new Token() { Key = "{{year}}", DisplayName = PatternGeneratorResource.YearTokenName }) { }

    protected override string ResolveToken(string token, ITokenResolverContext context)
    {
        return DateTime.Now.Year.ToString();
    }
}

public class MonthTokenResolver : TokenResolverBase, IIdPatternTokenResolver, IMessageTemplateTokenResolver
{
    public MonthTokenResolver() : base(new Token() { Key = "{{month}}", DisplayName = PatternGeneratorResource.MonthTokenName }) { }

    protected override string ResolveToken(string token, ITokenResolverContext context)
    {
        return DateTime.Now.Month.ToString("D2");
    }
}

public class DayTokenResolver : TokenResolverBase, IIdPatternTokenResolver, IMessageTemplateTokenResolver
{
    public DayTokenResolver() : base(new Token() { Key = "{{day}}", DisplayName = PatternGeneratorResource.DayTokenName }) { }

    protected override string ResolveToken(string token, ITokenResolverContext context)
    {
        return DateTime.Now.Day.ToString("D2");
    }
}

public class DateTokenResolver : TokenResolverBase, IIdPatternTokenResolver, IMessageTemplateTokenResolver
{
    public DateTokenResolver() : base(new Token() { Key = "{{date}}", DisplayName = PatternGeneratorResource.DateTokenName }) { }

    protected override string ResolveToken(string token, ITokenResolverContext context)
    {
        return DateTime.Now.ToString("yyyyMMdd");
    }
}

public class CounterTokenResolver : TokenResolverBase, IIdPatternTokenResolver
{
    public CounterTokenResolver() : base(new Token() { Key = RequiredTokensKeys.CounterToken, DisplayName = PatternGeneratorResource.CounterTokenName })
    {
    }

    protected override string ResolveToken(string token, ITokenResolverContext context)
    {
        if (context is ICounterTokenResolverContext concreteContext)
        {
            return (concreteContext.Counter + 1).ToString();
        }

        return token;
    }
}

public class ClientIdTokenResolver : TokenResolverBase, IIdPatternTokenResolver
{
    public ClientIdTokenResolver() : base(new Token() { Key = "{{clientId}}", DisplayName = PatternGeneratorResource.ClientIdTokenName })
    {
    }

    protected override string ResolveToken(string token, ITokenResolverContext context)
    {
        if (context is IClientIdTokenResolverContext concreteContext)
        {
            return concreteContext.ClientId.ToString();
        }

        return token;
    }
}

public class ClientNameTokenResolver : TokenResolverBase, IMessageTemplateTokenResolver
{
    public ClientNameTokenResolver() : base(new Token() { Key = "{{client name}}", DisplayName = PatternGeneratorResource.ClientNameTokenName })
    {
    }

    protected override string ResolveToken(string token, ITokenResolverContext context)
    {
        if (context is IClientNameTokenResolverContext concreteContext)
        {
            return concreteContext.ClientName.ToString();
        }

        return token;
    }
}

public class DueDateTokenResolver : TokenResolverBase, IIdPatternTokenResolver, IMessageTemplateTokenResolver
{
    public DueDateTokenResolver() : base(new Token() { Key = "{{due date}}", DisplayName = PatternGeneratorResource.DueDateTokenName })
    {
    }

    protected override string ResolveToken(string token, ITokenResolverContext context)
    {
        if (context is DueDateTokenResolverContext concreteContext)
        {
            return DateTime.Now.AddDays(concreteContext.DueDate).ToString("yyyyMMdd");
        }

        return token;
    }
}

public class InvoiceNumberTokenResolver : TokenResolverBase, IIdPatternTokenResolver, IMessageTemplateTokenResolver
{
    public InvoiceNumberTokenResolver() : base(new Token() { Key = "{{invoice number}}", DisplayName = PatternGeneratorResource.InvoiceNumberTokenName })
    {
    }

    protected override string ResolveToken(string token, ITokenResolverContext context)
    {
        if (context is InvoiceNumberTokenResolverContext concreteContext)
        {
            return concreteContext.InvoiceIdentifier.ToString();
        }

        return token;
    }
}

public interface DueDateTokenResolverContext : ITokenResolverContext
{
    int DueDate { get; set; }
}

public interface InvoiceNumberTokenResolverContext : ITokenResolverContext
{
    string InvoiceIdentifier { get; set; }
}

public interface IClientNameTokenResolverContext : ITokenResolverContext
{
    string ClientName { get; set; }
}

public interface IClientIdTokenResolverContext : ITokenResolverContext
{
    int ClientId { get; set; }
}

public interface ICounterTokenResolverContext : ITokenResolverContext
{
    int Counter { get; set; }
}

public static class ServiceExtention
{
    public static void RegisterTokenResolvers(this IServiceCollection services)
    {
        RegisterIdPatternTokenResolvers(services);
        RegisterMessageTemplateTokenResolvers(services);
    }
    public static void RegisterIdPatternTokenResolvers(this IServiceCollection services)
    {
        services.AddTransient<IIdPatternTokenResolver, YearTokenResolver>();
        services.AddTransient<IIdPatternTokenResolver, MonthTokenResolver>();
        services.AddTransient<IIdPatternTokenResolver, DayTokenResolver>();
        services.AddTransient<IIdPatternTokenResolver, DateTokenResolver>();
        services.AddTransient<IIdPatternTokenResolver, CounterTokenResolver>();
        services.AddTransient<IIdPatternTokenResolver, ClientIdTokenResolver>();
    }

    private static void RegisterMessageTemplateTokenResolvers(this IServiceCollection services)
    {
        services.AddTransient<IMessageTemplateTokenResolver, YearTokenResolver>();
        services.AddTransient<IMessageTemplateTokenResolver, MonthTokenResolver>();
        services.AddTransient<IMessageTemplateTokenResolver, DayTokenResolver>();
        services.AddTransient<IMessageTemplateTokenResolver, DateTokenResolver>();
        services.AddTransient<IMessageTemplateTokenResolver, DueDateTokenResolver>();
        services.AddTransient<IMessageTemplateTokenResolver, InvoiceNumberTokenResolver>();
        services.AddTransient<IMessageTemplateTokenResolver, ClientNameTokenResolver>();
    }
}