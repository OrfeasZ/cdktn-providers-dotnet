using Amazon.JSII.Runtime.Deputy;

#pragma warning disable CS0672,CS0809,CS1591

namespace azurerm.LbOutboundRule
{
    #pragma warning disable CS8618

    [JsiiByValue(fqn: "azurerm.lbOutboundRule.LbOutboundRuleFrontendIpConfiguration")]
    public class LbOutboundRuleFrontendIpConfiguration : azurerm.LbOutboundRule.ILbOutboundRuleFrontendIpConfiguration
    {
        /// <summary>The name of the Frontend IP Configuration.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/lb_outbound_rule#name LbOutboundRule#name}
        /// </remarks>
        [JsiiProperty(name: "name", typeJson: "{\"primitive\":\"string\"}")]
        public string Name
        {
            get;
            set;
        }
    }
}
