using Amazon.JSII.Runtime.Deputy;

#pragma warning disable CS0672,CS0809,CS1591

namespace azurerm.Eventhub
{
    #pragma warning disable CS8618

    [JsiiByValue(fqn: "azurerm.eventhub.EventhubCaptureDescriptionDestination")]
    public class EventhubCaptureDescriptionDestination : azurerm.Eventhub.IEventhubCaptureDescriptionDestination
    {
        /// <summary>The Blob naming convention for archiving.</summary>
        /// <remarks>
        /// e.g. <c>{Namespace}/{EventHub}/{PartitionId}/{Year}/{Month}/{Day}/{Hour}/{Minute}/{Second}</c>. Here all the parameters (Namespace, EventHub, etc.) are mandatory irrespective of order.
        ///
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/eventhub#archive_name_format Eventhub#archive_name_format}
        /// </remarks>
        [JsiiProperty(name: "archiveNameFormat", typeJson: "{\"primitive\":\"string\"}")]
        public string ArchiveNameFormat
        {
            get;
            set;
        }

        /// <summary>The name of the Container within the Blob Storage Account where messages should be archived.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/eventhub#blob_container_name Eventhub#blob_container_name}
        /// </remarks>
        [JsiiProperty(name: "blobContainerName", typeJson: "{\"primitive\":\"string\"}")]
        public string BlobContainerName
        {
            get;
            set;
        }

        /// <summary>The Name of the Destination where the capture should take place.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/eventhub#name Eventhub#name}
        /// </remarks>
        [JsiiProperty(name: "name", typeJson: "{\"primitive\":\"string\"}")]
        public string Name
        {
            get;
            set;
        }

        /// <summary>The ID of the Blob Storage Account where messages should be archived.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/eventhub#storage_account_id Eventhub#storage_account_id}
        /// </remarks>
        [JsiiProperty(name: "storageAccountId", typeJson: "{\"primitive\":\"string\"}")]
        public string StorageAccountId
        {
            get;
            set;
        }

        /// <summary>The ID of the User Assigned Identity that is used to authenticate the Blob Storage Account where messages should be archived.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/eventhub#storage_authentication_id Eventhub#storage_authentication_id}
        /// </remarks>
        [JsiiOptional]
        [JsiiProperty(name: "storageAuthenticationId", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
        public string? StorageAuthenticationId
        {
            get;
            set;
        }

        /// <summary>The identity used to authenticate the Blob Storage Account where messages should be archived.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/eventhub#storage_authentication_type Eventhub#storage_authentication_type}
        /// </remarks>
        [JsiiOptional]
        [JsiiProperty(name: "storageAuthenticationType", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
        public string? StorageAuthenticationType
        {
            get;
            set;
        }
    }
}
