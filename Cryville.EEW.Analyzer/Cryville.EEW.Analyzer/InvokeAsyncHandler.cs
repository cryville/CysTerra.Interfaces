using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.Diagnostics;
using Microsoft.CodeAnalysis.Operations;
using System;
using System.Collections.Immutable;

namespace Cryville.EEW.Analyzer {
	using static ResourceHelpers;
	using static Resources;

	[DiagnosticAnalyzer(LanguageNames.CSharp, LanguageNames.VisualBasic)]
	public class InvokeAsyncHandler : DiagnosticAnalyzer {
		static readonly LocalizableString Title = CreateLocalizableResourceString(nameof(InvokeAsyncHandlerTitle));
		static readonly LocalizableString MessageFormat = CreateLocalizableResourceString(nameof(InvokeAsyncHandlerMessageFormat));
		static readonly LocalizableString Description = CreateLocalizableResourceString(nameof(InvokeAsyncHandlerDescription));

		public const string DiagnosticId = "CRYVEEW1005";
		const string Category = "Usage";
		static readonly DiagnosticDescriptor Rule = new(DiagnosticId, Title, MessageFormat, Category, DiagnosticSeverity.Warning, true, Description);
		public override ImmutableArray<DiagnosticDescriptor> SupportedDiagnostics => [Rule];

		public override void Initialize(AnalysisContext context) {
			if (context is null) throw new ArgumentNullException(nameof(context));
			context.ConfigureGeneratedCodeAnalysis(GeneratedCodeAnalysisFlags.None);
			context.EnableConcurrentExecution();

			context.RegisterCompilationStartAction(InitializeWorker);
		}

		void InitializeWorker(CompilationStartAnalysisContext context) {
			try {
				var ia = new InternalAnalyzer(context.Compilation);
				context.RegisterOperationAction(ia.Analyze, OperationKind.Invocation);
			}
			catch (TypeLoadException) { }
		}

		sealed class InternalAnalyzer {
			readonly INamedTypeSymbol AsyncHandlerType;
			readonly ISymbol AsyncHandlerInvokeMethod;
			public InternalAnalyzer(Compilation compilation) {
				AsyncHandlerType = compilation.GetType("Cryville.EEW.AsyncHandler`1");
				AsyncHandlerInvokeMethod = AsyncHandlerType.GetSingleMember("Invoke");
			}

			public void Analyze(OperationAnalysisContext context) {
				if (context.Operation is not IInvocationOperation invocationOp)
					return;
				if (invocationOp.Instance is not { } instance || !SymbolEqualityComparer.Default.Equals(instance.Type?.OriginalDefinition, AsyncHandlerType))
					return;
				var method = invocationOp.TargetMethod;
				if (!SymbolEqualityComparer.Default.Equals(method.OriginalDefinition, AsyncHandlerInvokeMethod))
					return;
				context.ReportDiagnostic(Diagnostic.Create(Rule, invocationOp.Syntax.GetLocation(), method.ToDisplayString(SymbolDisplayFormat.CSharpShortErrorMessageFormat)));
			}
		}
	}
}
