using Amazon.JSII.Runtime.Deputy;

#pragma warning disable CS0672,CS0809,CS1591

namespace azurerm.SynapseLinkedService
{
    #pragma warning disable CS8618

    [JsiiByValue(fqn: "azurerm.synapseLinkedService.SynapseLinkedServiceIntegrationRuntime")]
    public class SynapseLinkedServiceIntegrationRuntime : azurerm.SynapseLinkedService.ISynapseLinkedServiceIntegrationRuntime
    {
        /// <summary>The integration runtime reference to associate with the Synapse Linked Service.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/synapse_linked_service#name SynapseLinkedService#name}
        /// </remarks>
        [JsiiProperty(name: "name", typeJson: "{\"primitive\":\"string\"}")]
        public string Name
        {
            get;
            set;
        }

        /// <summary>A map of parameters to associate with the integration runtime.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/synapse_linked_service#parameters SynapseLinkedService#parameters}
        /// </remarks>
        [JsiiOptional]
        [JsiiProperty(name: "parameters", typeJson: "{\"collection\":{\"elementtype\":{\"primitive\":\"string\"},\"kind\":\"map\"}}", isOptional: true)]
        public System.Collections.Generic.IDictionary<string, string>? Parameters
        {
            get;
            set;
        }
    }
}
