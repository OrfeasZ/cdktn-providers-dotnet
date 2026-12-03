using Amazon.JSII.Runtime.Deputy;

#pragma warning disable CS0672,CS0809,CS1591

namespace azurerm.BatchAccount
{
    [JsiiInterface(nativeType: typeof(IBatchAccountNetworkProfileNodeManagementAccessIpRule), fullyQualifiedName: "azurerm.batchAccount.BatchAccountNetworkProfileNodeManagementAccessIpRule")]
    public interface IBatchAccountNetworkProfileNodeManagementAccessIpRule
    {
        /// <summary>The CIDR block from which requests will match the rule.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/batch_account#ip_range BatchAccount#ip_range}
        /// </remarks>
        [JsiiProperty(name: "ipRange", typeJson: "{\"primitive\":\"string\"}")]
        string IpRange
        {
            get;
        }

        /// <summary>The action of the IP rule.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/batch_account#action BatchAccount#action}
        /// </remarks>
        [JsiiProperty(name: "action", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
        [Amazon.JSII.Runtime.Deputy.JsiiOptional]
        string? Action
        {
            get
            {
                return null;
            }
        }

        [JsiiTypeProxy(nativeType: typeof(IBatchAccountNetworkProfileNodeManagementAccessIpRule), fullyQualifiedName: "azurerm.batchAccount.BatchAccountNetworkProfileNodeManagementAccessIpRule")]
        internal sealed class _Proxy : DeputyBase, azurerm.BatchAccount.IBatchAccountNetworkProfileNodeManagementAccessIpRule
        {
            private _Proxy(ByRefValue reference): base(reference)
            {
            }

            /// <summary>The CIDR block from which requests will match the rule.</summary>
            /// <remarks>
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/batch_account#ip_range BatchAccount#ip_range}
            /// </remarks>
            [JsiiProperty(name: "ipRange", typeJson: "{\"primitive\":\"string\"}")]
            public string IpRange
            {
                get => GetInstanceProperty<string>()!;
            }

            /// <summary>The action of the IP rule.</summary>
            /// <remarks>
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/batch_account#action BatchAccount#action}
            /// </remarks>
            [JsiiOptional]
            [JsiiProperty(name: "action", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
            public string? Action
            {
                get => GetInstanceProperty<string?>();
            }
        }
    }
}
