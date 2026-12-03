using Amazon.JSII.Runtime.Deputy;

#pragma warning disable CS0672,CS0809,CS1591

namespace azurerm.ChaosStudioExperiment
{
    #pragma warning disable CS8618

    [JsiiByValue(fqn: "azurerm.chaosStudioExperiment.ChaosStudioExperimentStepsBranchActions")]
    public class ChaosStudioExperimentStepsBranchActions : azurerm.ChaosStudioExperiment.IChaosStudioExperimentStepsBranchActions
    {
        /// <summary>The type of action that should be added to the experiment.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/chaos_studio_experiment#action_type ChaosStudioExperiment#action_type}
        /// </remarks>
        [JsiiProperty(name: "actionType", typeJson: "{\"primitive\":\"string\"}")]
        public string ActionType
        {
            get;
            set;
        }

        /// <summary>An ISO8601 formatted string specifying the duration for a `delay` or `continuous` action.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/chaos_studio_experiment#duration ChaosStudioExperiment#duration}
        /// </remarks>
        [JsiiOptional]
        [JsiiProperty(name: "duration", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
        public string? Duration
        {
            get;
            set;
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
            get;
            set;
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
            get;
            set;
        }

        /// <summary>The Unique Resource Name of the action, this value is provided by the `azurerm_chaos_studio_capability` resource e.g. `azurerm_chaos_studio_capability.example.urn`. This must be specified if the `action_type` is `continuous` or `discrete`.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/chaos_studio_experiment#urn ChaosStudioExperiment#urn}
        /// </remarks>
        [JsiiOptional]
        [JsiiProperty(name: "urn", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
        public string? Urn
        {
            get;
            set;
        }
    }
}
