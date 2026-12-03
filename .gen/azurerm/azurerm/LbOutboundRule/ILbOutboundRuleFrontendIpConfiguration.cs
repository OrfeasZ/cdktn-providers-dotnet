using Amazon.JSII.Runtime.Deputy;

#pragma warning disable CS0672,CS0809,CS1591

namespace azurerm.LbOutboundRule
{
    [JsiiInterface(nativeType: typeof(ILbOutboundRuleFrontendIpConfiguration), fullyQualifiedName: "azurerm.lbOutboundRule.LbOutboundRuleFrontendIpConfiguration")]
    public interface ILbOutboundRuleFrontendIpConfiguration
    {
        /// <summary>The name of the Frontend IP Configuration.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/lb_outbound_rule#name LbOutboundRule#name}
        /// </remarks>
        [JsiiProperty(name: "name", typeJson: "{\"primitive\":\"string\"}")]
        string Name
        {
            get;
        }

        [JsiiTypeProxy(nativeType: typeof(ILbOutboundRuleFrontendIpConfiguration), fullyQualifiedName: "azurerm.lbOutboundRule.LbOutboundRuleFrontendIpConfiguration")]
        internal sealed class _Proxy : DeputyBase, azurerm.LbOutboundRule.ILbOutboundRuleFrontendIpConfiguration
        {
            private _Proxy(ByRefValue reference): base(reference)
            {
            }

            /// <summary>The name of the Frontend IP Configuration.</summary>
            /// <remarks>
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/lb_outbound_rule#name LbOutboundRule#name}
            /// </remarks>
            [JsiiProperty(name: "name", typeJson: "{\"primitive\":\"string\"}")]
            public string Name
            {
                get => GetInstanceProperty<string>()!;
            }
        }
    }
}
