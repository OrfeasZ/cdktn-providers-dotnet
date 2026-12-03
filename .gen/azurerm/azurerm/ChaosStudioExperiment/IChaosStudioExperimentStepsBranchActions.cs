using Amazon.JSII.Runtime.Deputy;

#pragma warning disable CS0672,CS0809,CS1591

namespace azurerm.ChaosStudioExperiment
{
    [JsiiInterface(nativeType: typeof(IChaosStudioExperimentStepsBranchActions), fullyQualifiedName: "azurerm.chaosStudioExperiment.ChaosStudioExperimentStepsBranchActions")]
    public interface IChaosStudioExperimentStepsBranchActions
    {
        /// <summary>The type of action that should be added to the experiment.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/chaos_studio_experiment#action_type ChaosStudioExperiment#action_type}
        /// </remarks>
        [JsiiProperty(name: "actionType", typeJson: "{\"primitive\":\"string\"}")]
        string ActionType
        {
            get;
        }

        /// <summary>An ISO8601 formatted string specifying the duration for a `delay` or `continuous` action.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/chaos_studio_experiment#duration ChaosStudioExperiment#duration}
        /// </remarks>
        [JsiiProperty(name: "duration", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
        [Amazon.JSII.Runtime.Deputy.JsiiOptional]
        string? Duration
        {
            get
            {
                return null;
            }
        }

        /// <summary>A key-value map of additional parameters to configure the action.</summary>
        /// <remarks>
        /// The values that are accepted by this depend on the <c>urn</c> i.e. the capability/fault that is applied.
        ///
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/chaos_studio_experiment#parameters ChaosStudioExperiment#parameters}
        /// </remarks>
        [JsiiProperty(name: "parameters", typeJson: "{\"collection\":{\"elementtype\":{\"primitive\":\"string\"},\"kind\":\"map\"}}", isOptional: true)]
        [Amazon.JSII.Runtime.Deputy.JsiiOptional]
        System.Collections.Generic.IDictionary<string, string>? Parameters
        {
            get
            {
                return null;
            }
        }

        /// <summary>The name of the Selector to which this action should apply to.</summary>
        /// <remarks>
        /// This must be specified if the <c>action_type</c> is <c>continuous</c> or <c>discrete</c>.
        ///
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/chaos_studio_experiment#selector_name ChaosStudioExperiment#selector_name}
        /// </remarks>
        [JsiiProperty(name: "selectorName", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
        [Amazon.JSII.Runtime.Deputy.JsiiOptional]
        string? SelectorName
        {
            get
            {
                return null;
            }
        }

        /// <summary>The Unique Resource Name of the action, this value is provided by the `azurerm_chaos_studio_capability` resource e.g. `azurerm_chaos_studio_capability.example.urn`. This must be specified if the `action_type` is `continuous` or `discrete`.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/chaos_studio_experiment#urn ChaosStudioExperiment#urn}
        /// </remarks>
        [JsiiProperty(name: "urn", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
        [Amazon.JSII.Runtime.Deputy.JsiiOptional]
        string? Urn
        {
            get
            {
                return null;
            }
        }

        [JsiiTypeProxy(nativeType: typeof(IChaosStudioExperimentStepsBranchActions), fullyQualifiedName: "azurerm.chaosStudioExperiment.ChaosStudioExperimentStepsBranchActions")]
        internal sealed class _Proxy : DeputyBase, azurerm.ChaosStudioExperiment.IChaosStudioExperimentStepsBranchActions
        {
            private _Proxy(ByRefValue reference): base(reference)
            {
            }

            /// <summary>The type of action that should be added to the experiment.</summary>
            /// <remarks>
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/chaos_studio_experiment#action_type ChaosStudioExperiment#action_type}
            /// </remarks>
            [JsiiProperty(name: "actionType", typeJson: "{\"primitive\":\"string\"}")]
            public string ActionType
            {
                get => GetInstanceProperty<string>()!;
            }

            /// <summary>An ISO8601 formatted string specifying the duration for a `delay` or `continuous` action.</summary>
            /// <remarks>
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/chaos_studio_experiment#duration ChaosStudioExperiment#duration}
            /// </remarks>
            [JsiiOptional]
            [JsiiProperty(name: "duration", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
            public string? Duration
            {
                get => GetInstanceProperty<string?>();
            }

            /// <summary>A key-value map of additional parameters to configure the action.</summary>
            /// <remarks>
            /// The values that are accepted by this depend on the <c>urn</c> i.e. the capability/fault that is applied.
            ///
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/chaos_studio_experiment#parameters ChaosStudioExperiment#parameters}
            /// </remarks>
            [JsiiOptional]
            [JsiiProperty(name: "parameters", typeJson: "{\"collection\":{\"elementtype\":{\"primitive\":\"string\"},\"kind\":\"map\"}}", isOptional: true)]
            public System.Collections.Generic.IDictionary<string, string>? Parameters
            {
                get => GetInstanceProperty<System.Collections.Generic.IDictionary<string, string>?>();
            }

            /// <summary>The name of the Selector to which this action should apply to.</summary>
            /// <remarks>
            /// This must be specified if the <c>action_type</c> is <c>continuous</c> or <c>discrete</c>.
            ///
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/chaos_studio_experiment#selector_name ChaosStudioExperiment#selector_name}
            /// </remarks>
            [JsiiOptional]
            [JsiiProperty(name: "selectorName", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
            public string? SelectorName
            {
                get => GetInstanceProperty<string?>();
            }

            /// <summary>The Unique Resource Name of the action, this value is provided by the `azurerm_chaos_studio_capability` resource e.g. `azurerm_chaos_studio_capability.example.urn`. This must be specified if the `action_type` is `continuous` or `discrete`.</summary>
            /// <remarks>
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/chaos_studio_experiment#urn ChaosStudioExperiment#urn}
            /// </remarks>
            [JsiiOptional]
            [JsiiProperty(name: "urn", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
            public string? Urn
            {
                get => GetInstanceProperty<string?>();
            }
        }
    }
}
