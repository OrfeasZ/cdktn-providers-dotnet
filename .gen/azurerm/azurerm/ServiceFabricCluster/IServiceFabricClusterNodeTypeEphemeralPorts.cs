using Amazon.JSII.Runtime.Deputy;

#pragma warning disable CS0672,CS0809,CS1591

namespace azurerm.ServiceFabricCluster
{
    [JsiiInterface(nativeType: typeof(IServiceFabricClusterNodeTypeEphemeralPorts), fullyQualifiedName: "azurerm.serviceFabricCluster.ServiceFabricClusterNodeTypeEphemeralPorts")]
    public interface IServiceFabricClusterNodeTypeEphemeralPorts
    {
        /// <summary>The end of the Ephemeral Port Range on this Node Type.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/service_fabric_cluster#end_port ServiceFabricCluster#end_port}
        /// </remarks>
        [JsiiProperty(name: "endPort", typeJson: "{\"primitive\":\"number\"}")]
        double EndPort
        {
            get;
        }

        /// <summary>The start of the Ephemeral Port Range on this Node Type.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/service_fabric_cluster#start_port ServiceFabricCluster#start_port}
        /// </remarks>
        [JsiiProperty(name: "startPort", typeJson: "{\"primitive\":\"number\"}")]
        double StartPort
        {
            get;
        }

        [JsiiTypeProxy(nativeType: typeof(IServiceFabricClusterNodeTypeEphemeralPorts), fullyQualifiedName: "azurerm.serviceFabricCluster.ServiceFabricClusterNodeTypeEphemeralPorts")]
        internal sealed class _Proxy : DeputyBase, azurerm.ServiceFabricCluster.IServiceFabricClusterNodeTypeEphemeralPorts
        {
            private _Proxy(ByRefValue reference): base(reference)
            {
            }

            /// <summary>The end of the Ephemeral Port Range on this Node Type.</summary>
            /// <remarks>
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/service_fabric_cluster#end_port ServiceFabricCluster#end_port}
            /// </remarks>
            [JsiiProperty(name: "endPort", typeJson: "{\"primitive\":\"number\"}")]
            public double EndPort
            {
                get => GetInstanceProperty<double>()!;
            }

            /// <summary>The start of the Ephemeral Port Range on this Node Type.</summary>
            /// <remarks>
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/service_fabric_cluster#start_port ServiceFabricCluster#start_port}
            /// </remarks>
            [JsiiProperty(name: "startPort", typeJson: "{\"primitive\":\"number\"}")]
            public double StartPort
            {
                get => GetInstanceProperty<double>()!;
            }
        }
    }
}
