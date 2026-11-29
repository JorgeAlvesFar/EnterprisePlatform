using System.Collections.Generic;
using System.Linq;
using System.Text;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.Text;

namespace EnterprisePlatform.DI.Generator;

[Generator]
public sealed class DependencyRegistrationGenerator : IIncrementalGenerator
{
    private static readonly DiagnosticDescriptor MissingInterfaceRule = new(
        id: "EPDI001",
        title: "Missing expected DI interface",
        messageFormat: "Type '{0}' matches DI convention but does not implement expected interface '{1}'",
        category: "DependencyInjection",
        defaultSeverity: DiagnosticSeverity.Error,
        isEnabledByDefault: true);

    private static readonly DiagnosticDescriptor ConflictingImplementationRule = new(
        id: "EPDI002",
        title: "Conflicting DI implementation",
        messageFormat: "Interface '{0}' has more than one convention-based implementation: '{1}' and '{2}'",
        category: "DependencyInjection",
        defaultSeverity: DiagnosticSeverity.Error,
        isEnabledByDefault: true);

    private sealed class ConventionRule
    {
        public string NamespacePrefix { get; }
        public string Suffix { get; }

        public ConventionRule(string namespacePrefix, string suffix)
        {
            NamespacePrefix = namespacePrefix;
            Suffix = suffix;
        }
    }

    // Hub: Service / DataAccess / Validator — aqui DataAccess vira Repository.
    private static readonly ConventionRule[] ConventionRules =
    [
        new("EnterprisePlatform.Application.Services", "Service"),
        new("EnterprisePlatform.Infrastructure.Repositories", "Repository"),
        new("EnterprisePlatform.Api.Validators", "Validator"),
    ];

    public void Initialize(IncrementalGeneratorInitializationContext context)
    {
        context.RegisterSourceOutput(context.CompilationProvider, static (spc, compilation) =>
        {
            GenerateRegistrationCode(spc, compilation);
        });
    }

    private static void GenerateRegistrationCode(SourceProductionContext context, Compilation compilation)
    {
        var targetAssemblies = new HashSet<IAssemblySymbol>(
            compilation.SourceModule.ReferencedAssemblySymbols.Append(compilation.Assembly),
            SymbolEqualityComparer.Default);

        var registrations = new List<(INamedTypeSymbol ServiceType, INamedTypeSymbol ImplementationType)>();
        var mappedServices = new Dictionary<INamedTypeSymbol, INamedTypeSymbol>(SymbolEqualityComparer.Default);

        foreach (var assembly in targetAssemblies)
        {
            foreach (var implementationType in GetAllTypes(assembly.GlobalNamespace))
            {
                if (!IsConventionTarget(implementationType))
                    continue;

                var expectedInterfaceName = "I" + implementationType.Name;
                var serviceType = implementationType.AllInterfaces
                    .FirstOrDefault(i => i.Name == expectedInterfaceName);

                if (serviceType is null)
                {
                    context.ReportDiagnostic(Diagnostic.Create(
                        MissingInterfaceRule,
                        implementationType.Locations.FirstOrDefault(),
                        implementationType.ToDisplayString(),
                        expectedInterfaceName));
                    continue;
                }

                if (mappedServices.TryGetValue(serviceType, out var existingImplementation)
                    && !SymbolEqualityComparer.Default.Equals(existingImplementation, implementationType))
                {
                    context.ReportDiagnostic(Diagnostic.Create(
                        ConflictingImplementationRule,
                        implementationType.Locations.FirstOrDefault(),
                        serviceType.ToDisplayString(),
                        existingImplementation.ToDisplayString(),
                        implementationType.ToDisplayString()));
                    continue;
                }

                mappedServices[serviceType] = implementationType;

                if (!registrations.Any(r =>
                    SymbolEqualityComparer.Default.Equals(r.ServiceType, serviceType)
                    && SymbolEqualityComparer.Default.Equals(r.ImplementationType, implementationType)))
                {
                    registrations.Add((serviceType, implementationType));
                }
            }
        }

        var source = BuildSource(registrations);
        context.AddSource("GeneratedSolutionDependencyInjectionExtensions.g.cs", SourceText.From(source, Encoding.UTF8));
    }

    private static bool IsConventionTarget(INamedTypeSymbol type)
    {
        if (type.TypeKind != TypeKind.Class || type.IsAbstract || type.DeclaredAccessibility != Accessibility.Public)
            return false;

        var namespaceName = type.ContainingNamespace?.ToDisplayString() ?? string.Empty;

        foreach (var rule in ConventionRules)
        {
            if (namespaceName.StartsWith(rule.NamespacePrefix, System.StringComparison.Ordinal)
                && type.Name.EndsWith(rule.Suffix, System.StringComparison.Ordinal))
            {
                return true;
            }
        }

        return false;
    }

    private static IEnumerable<INamedTypeSymbol> GetAllTypes(INamespaceSymbol namespaceSymbol)
    {
        foreach (var member in namespaceSymbol.GetMembers())
        {
            if (member is INamespaceSymbol nestedNamespace)
            {
                foreach (var nestedType in GetAllTypes(nestedNamespace))
                    yield return nestedType;
                continue;
            }

            if (member is INamedTypeSymbol type)
            {
                foreach (var nestedType in GetNestedTypes(type))
                    yield return nestedType;
            }
        }
    }

    private static IEnumerable<INamedTypeSymbol> GetNestedTypes(INamedTypeSymbol type)
    {
        yield return type;
        foreach (var nestedType in type.GetTypeMembers())
        {
            foreach (var nested in GetNestedTypes(nestedType))
                yield return nested;
        }
    }

    private static string BuildSource(IReadOnlyList<(INamedTypeSymbol ServiceType, INamedTypeSymbol ImplementationType)> registrations)
    {
        var ordered = registrations
            .OrderBy(r => r.ServiceType.ToDisplayString(), System.StringComparer.Ordinal)
            .ToList();

        var sb = new StringBuilder();
        sb.AppendLine("using Microsoft.Extensions.DependencyInjection;");
        sb.AppendLine();
        sb.AppendLine("namespace EnterprisePlatform.Api.DependencyInjection;");
        sb.AppendLine();
        sb.AppendLine("public static class GeneratedSolutionDependencyInjectionExtensions");
        sb.AppendLine("{");
        sb.AppendLine("    public static IServiceCollection AddGeneratedSolutionDependencies(this IServiceCollection services)");
        sb.AppendLine("    {");
        sb.AppendLine("        ArgumentNullException.ThrowIfNull(services);");
        sb.AppendLine();

        foreach (var registration in ordered)
        {
            var serviceName = registration.ServiceType.ToDisplayString(SymbolDisplayFormat.FullyQualifiedFormat);
            var implementationName = registration.ImplementationType.ToDisplayString(SymbolDisplayFormat.FullyQualifiedFormat);
            sb.AppendLine($"        services.AddScoped<{serviceName}, {implementationName}>();");
        }

        sb.AppendLine();
        sb.AppendLine("        return services;");
        sb.AppendLine("    }");
        sb.AppendLine("}");
        return sb.ToString();
    }
}
