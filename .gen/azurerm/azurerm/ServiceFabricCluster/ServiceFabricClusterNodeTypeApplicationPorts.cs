using Amazon.JSII.Runtime.Deputy;

#pragma warning disable CS0672,CS0809,CS1591

namespace azurerm.ServiceFabricCluster
{
    #pragma warning disable CS8618

    [JsiiByValue(fqn: "azurerm.serviceFabricCluster.ServiceFabricClusterNodeTypeApplicationPorts")]
    public class ServiceFabricClusterNodeTypeApplicationPorts : azurerm.ServiceFabricCluster.IServiceFabricClusterNodeTypeApplicationPorts
    {
        /// <summary>The end of the Application Port Range on this Node Type.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/service_fabric_cluster#end_port ServiceFabricCluster#end_port}
        /// </remarks>
        [JsiiProperty(name: "endPort", typeJson: "{\"primitive\":\"number\"}")]
        public double EndPort
        {
            get;
            set;
        }

        /// <summary>The start of the Application Port Range on this Node Type.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/service_fabric_cluster#start_port ServiceFabricCluster#start_port}
        /// </remarks>
        [JsiiProperty(name: "startPort", typeJson: "{\"primitive\":\"number\"}")]
        public double StartPort
        {
            get;
            set;
        }
    }
}
