using Amazon.JSII.Runtime.Deputy;

#pragma warning disable CS0672,CS0809,CS1591

namespace azurerm.ServiceFabricCluster
{
    #pragma warning disable CS8618

    [JsiiByValue(fqn: "azurerm.serviceFabricCluster.ServiceFabricClusterDiagnosticsConfig")]
    public class ServiceFabricClusterDiagnosticsConfig : azurerm.ServiceFabricCluster.IServiceFabricClusterDiagnosticsConfig
    {
        /// <summary>The Blob Endpoint of the Storage Account.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/service_fabric_cluster#blob_endpoint ServiceFabricCluster#blob_endpoint}
        /// </remarks>
        [JsiiProperty(name: "blobEndpoint", typeJson: "{\"primitive\":\"string\"}")]
        public string BlobEndpoint
        {
            get;
            set;
        }

        /// <summary>The protected diagnostics storage key name, such as `StorageAccountKey1`.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/service_fabric_cluster#protected_account_key_name ServiceFabricCluster#protected_account_key_name}
        /// </remarks>
        [JsiiProperty(name: "protectedAccountKeyName", typeJson: "{\"primitive\":\"string\"}")]
        public string ProtectedAccountKeyName
        {
            get;
            set;
        }

        /// <summary>The Queue Endpoint of the Storage Account.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/service_fabric_cluster#queue_endpoint ServiceFabricCluster#queue_endpoint}
        /// </remarks>
        [JsiiProperty(name: "queueEndpoint", typeJson: "{\"primitive\":\"string\"}")]
        public string QueueEndpoint
        {
            get;
            set;
        }

        /// <summary>The name of the Storage Account where the Diagnostics should be sent to.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/service_fabric_cluster#storage_account_name ServiceFabricCluster#storage_account_name}
        /// </remarks>
        [JsiiProperty(name: "storageAccountName", typeJson: "{\"primitive\":\"string\"}")]
        public string StorageAccountName
        {
            get;
            set;
        }

        /// <summary>The Table Endpoint of the Storage Account.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/service_fabric_cluster#table_endpoint ServiceFabricCluster#table_endpoint}
        /// </remarks>
        [JsiiProperty(name: "tableEndpoint", typeJson: "{\"primitive\":\"string\"}")]
        public string TableEndpoint
        {
            get;
            set;
        }
    }
}
