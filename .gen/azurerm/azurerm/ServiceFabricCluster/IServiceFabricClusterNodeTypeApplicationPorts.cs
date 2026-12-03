using Amazon.JSII.Runtime.Deputy;

#pragma warning disable CS0672,CS0809,CS1591

namespace azurerm.ServiceFabricCluster
{
    [JsiiInterface(nativeType: typeof(IServiceFabricClusterNodeTypeApplicationPorts), fullyQualifiedName: "azurerm.serviceFabricCluster.ServiceFabricClusterNodeTypeApplicationPorts")]
    public interface IServiceFabricClusterNodeTypeApplicationPorts
    {
        /// <summary>The end of the Application Port Range on this Node Type.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/service_fabric_cluster#end_port ServiceFabricCluster#end_port}
        /// </remarks>
        [JsiiProperty(name: "endPort", typeJson: "{\"primitive\":\"number\"}")]
        double EndPort
        {
            get;
        }

        /// <summary>The start of the Application Port Range on this Node Type.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/service_fabric_cluster#start_port ServiceFabricCluster#start_port}
        /// </remarks>
        [JsiiProperty(name: "startPort", typeJson: "{\"primitive\":\"number\"}")]
        double StartPort
        {
            get;
        }

        [JsiiTypeProxy(nativeType: typeof(IServiceFabricClusterNodeTypeApplicationPorts), fullyQualifiedName: "azurerm.serviceFabricCluster.ServiceFabricClusterNodeTypeApplicationPorts")]
        internal sealed class _Proxy : DeputyBase, azurerm.ServiceFabricCluster.IServiceFabricClusterNodeTypeApplicationPorts
        {
            private _Proxy(ByRefValue reference): base(reference)
            {
            }

            /// <summary>The end of the Application Port Range on this Node Type.</summary>
            /// <remarks>
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/service_fabric_cluster#end_port ServiceFabricCluster#end_port}
            /// </remarks>
            [JsiiProperty(name: "endPort", typeJson: "{\"primitive\":\"number\"}")]
            public double EndPort
            {
                get => GetInstanceProperty<double>()!;
            }

            /// <summary>The start of the Application Port Range on this Node Type.</summary>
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
