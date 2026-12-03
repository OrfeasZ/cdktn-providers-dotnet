using Amazon.JSII.Runtime.Deputy;

#pragma warning disable CS0672,CS0809,CS1591

namespace azurerm.BatchAccount
{
    [JsiiInterface(nativeType: typeof(IBatchAccountNetworkProfileNodeManagementAccess), fullyQualifiedName: "azurerm.batchAccount.BatchAccountNetworkProfileNodeManagementAccess")]
    public interface IBatchAccountNetworkProfileNodeManagementAccess
    {
        /// <summary>The default action.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/batch_account#default_action BatchAccount#default_action}
        /// </remarks>
        [JsiiProperty(name: "defaultAction", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
        [Amazon.JSII.Runtime.Deputy.JsiiOptional]
        string? DefaultAction
        {
            get
            {
                return null;
            }
        }

        /// <summary>ip_rule block.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/batch_account#ip_rule BatchAccount#ip_rule}
        /// <para>Type union: either <see cref="Io.Cdktn.IResolvable" /> or (<see cref="azurerm.BatchAccount.IBatchAccountNetworkProfileNodeManagementAccessIpRule" />)[]</para>
        /// </remarks>
        [JsiiProperty(name: "ipRule", typeJson: "{\"union\":{\"types\":[{\"fqn\":\"cdktn.IResolvable\"},{\"collection\":{\"elementtype\":{\"fqn\":\"azurerm.batchAccount.BatchAccountNetworkProfileNodeManagementAccessIpRule\"},\"kind\":\"array\"}}]}}", isOptional: true)]
        [Amazon.JSII.Runtime.Deputy.JsiiOptional]
        object? IpRule
        {
            get
            {
                return null;
            }
        }

        [JsiiTypeProxy(nativeType: typeof(IBatchAccountNetworkProfileNodeManagementAccess), fullyQualifiedName: "azurerm.batchAccount.BatchAccountNetworkProfileNodeManagementAccess")]
        internal sealed class _Proxy : DeputyBase, azurerm.BatchAccount.IBatchAccountNetworkProfileNodeManagementAccess
        {
            private _Proxy(ByRefValue reference): base(reference)
            {
            }

            /// <summary>The default action.</summary>
            /// <remarks>
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/batch_account#default_action BatchAccount#default_action}
            /// </remarks>
            [JsiiOptional]
            [JsiiProperty(name: "defaultAction", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
            public string? DefaultAction
            {
                get => GetInstanceProperty<string?>();
            }

            /// <summary>ip_rule block.</summary>
            /// <remarks>
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/batch_account#ip_rule BatchAccount#ip_rule}
            /// <para>Type union: either <see cref="Io.Cdktn.IResolvable" /> or (<see cref="azurerm.BatchAccount.IBatchAccountNetworkProfileNodeManagementAccessIpRule" />)[]</para>
            /// </remarks>
            [JsiiOptional]
            [JsiiProperty(name: "ipRule", typeJson: "{\"union\":{\"types\":[{\"fqn\":\"cdktn.IResolvable\"},{\"collection\":{\"elementtype\":{\"fqn\":\"azurerm.batchAccount.BatchAccountNetworkProfileNodeManagementAccessIpRule\"},\"kind\":\"array\"}}]}}", isOptional: true)]
            public object? IpRule
            {
                get => GetInstanceProperty<object?>();
            }
        }
    }
}
