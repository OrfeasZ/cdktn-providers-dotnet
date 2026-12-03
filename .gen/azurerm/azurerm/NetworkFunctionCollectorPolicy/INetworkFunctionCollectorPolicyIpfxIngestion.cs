using Amazon.JSII.Runtime.Deputy;

#pragma warning disable CS0672,CS0809,CS1591

namespace azurerm.NetworkFunctionCollectorPolicy
{
    [JsiiInterface(nativeType: typeof(INetworkFunctionCollectorPolicyIpfxIngestion), fullyQualifiedName: "azurerm.networkFunctionCollectorPolicy.NetworkFunctionCollectorPolicyIpfxIngestion")]
    public interface INetworkFunctionCollectorPolicyIpfxIngestion
    {
        /// <summary>A list of ingestion source resource IDs.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/network_function_collector_policy#source_resource_ids NetworkFunctionCollectorPolicy#source_resource_ids}
        /// </remarks>
        [JsiiProperty(name: "sourceResourceIds", typeJson: "{\"collection\":{\"elementtype\":{\"primitive\":\"string\"},\"kind\":\"array\"}}")]
        string[] SourceResourceIds
        {
            get;
        }

        [JsiiTypeProxy(nativeType: typeof(INetworkFunctionCollectorPolicyIpfxIngestion), fullyQualifiedName: "azurerm.networkFunctionCollectorPolicy.NetworkFunctionCollectorPolicyIpfxIngestion")]
        internal sealed class _Proxy : DeputyBase, azurerm.NetworkFunctionCollectorPolicy.INetworkFunctionCollectorPolicyIpfxIngestion
        {
            private _Proxy(ByRefValue reference): base(reference)
            {
            }

            /// <summary>A list of ingestion source resource IDs.</summary>
            /// <remarks>
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/network_function_collector_policy#source_resource_ids NetworkFunctionCollectorPolicy#source_resource_ids}
            /// </remarks>
            [JsiiProperty(name: "sourceResourceIds", typeJson: "{\"collection\":{\"elementtype\":{\"primitive\":\"string\"},\"kind\":\"array\"}}")]
            public string[] SourceResourceIds
            {
                get => GetInstanceProperty<string[]>()!;
            }
        }
    }
}
