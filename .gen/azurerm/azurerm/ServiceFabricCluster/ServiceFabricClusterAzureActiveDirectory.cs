using Amazon.JSII.Runtime.Deputy;

#pragma warning disable CS0672,CS0809,CS1591

namespace azurerm.ServiceFabricCluster
{
    #pragma warning disable CS8618

    [JsiiByValue(fqn: "azurerm.serviceFabricCluster.ServiceFabricClusterAzureActiveDirectory")]
    public class ServiceFabricClusterAzureActiveDirectory : azurerm.ServiceFabricCluster.IServiceFabricClusterAzureActiveDirectory
    {
        /// <summary>The Azure Active Directory Client ID which should be used for the Client Application.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/service_fabric_cluster#client_application_id ServiceFabricCluster#client_application_id}
        /// </remarks>
        [JsiiProperty(name: "clientApplicationId", typeJson: "{\"primitive\":\"string\"}")]
        public string ClientApplicationId
        {
            get;
            set;
        }

        /// <summary>The Azure Active Directory Cluster Application ID.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/service_fabric_cluster#cluster_application_id ServiceFabricCluster#cluster_application_id}
        /// </remarks>
        [JsiiProperty(name: "clusterApplicationId", typeJson: "{\"primitive\":\"string\"}")]
        public string ClusterApplicationId
        {
            get;
            set;
        }

        /// <summary>The Azure Active Directory Tenant ID.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/service_fabric_cluster#tenant_id ServiceFabricCluster#tenant_id}
        /// </remarks>
        [JsiiProperty(name: "tenantId", typeJson: "{\"primitive\":\"string\"}")]
        public string TenantId
        {
            get;
            set;
        }
    }
}
