using Amazon.JSII.Runtime.Deputy;

#pragma warning disable CS0672,CS0809,CS1591

namespace azurerm.EventgridPartnerNamespace
{
    #pragma warning disable CS8618

    [JsiiByValue(fqn: "azurerm.eventgridPartnerNamespace.EventgridPartnerNamespaceInboundIpRule")]
    public class EventgridPartnerNamespaceInboundIpRule : azurerm.EventgridPartnerNamespace.IEventgridPartnerNamespaceInboundIpRule
    {
        /// <summary>The IP mask (CIDR) to match on.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/eventgrid_partner_namespace#ip_mask EventgridPartnerNamespace#ip_mask}
        /// </remarks>
        [JsiiProperty(name: "ipMask", typeJson: "{\"primitive\":\"string\"}")]
        public string IpMask
        {
            get;
            set;
        }

        /// <summary>The action to take when the rule is matched.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/eventgrid_partner_namespace#action EventgridPartnerNamespace#action}
        /// </remarks>
        [JsiiOptional]
        [JsiiProperty(name: "action", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
        public string? Action
        {
            get;
            set;
        }
    }
}
