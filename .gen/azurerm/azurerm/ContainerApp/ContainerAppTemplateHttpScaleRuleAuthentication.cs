using Amazon.JSII.Runtime.Deputy;

#pragma warning disable CS0672,CS0809,CS1591

namespace azurerm.ContainerApp
{
    #pragma warning disable CS8618

    [JsiiByValue(fqn: "azurerm.containerApp.ContainerAppTemplateHttpScaleRuleAuthentication")]
    public class ContainerAppTemplateHttpScaleRuleAuthentication : azurerm.ContainerApp.IContainerAppTemplateHttpScaleRuleAuthentication
    {
        /// <summary>The name of the Container App Secret to use for this Scale Rule Authentication.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/container_app#secret_name ContainerApp#secret_name}
        /// </remarks>
        [JsiiProperty(name: "secretName", typeJson: "{\"primitive\":\"string\"}")]
        public string SecretName
        {
            get;
            set;
        }

        /// <summary>The Trigger Parameter name to supply the value retrieved from the `secret_name`.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/container_app#trigger_parameter ContainerApp#trigger_parameter}
        /// </remarks>
        [JsiiOptional]
        [JsiiProperty(name: "triggerParameter", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
        public string? TriggerParameter
        {
            get;
            set;
        }
    }
}
