using Amazon.JSII.Runtime.Deputy;

#pragma warning disable CS0672,CS0809,CS1591

namespace azurerm.BatchPool
{
    #pragma warning disable CS8618

    [JsiiByValue(fqn: "azurerm.batchPool.BatchPoolDiskEncryption")]
    public class BatchPoolDiskEncryption : azurerm.BatchPool.IBatchPoolDiskEncryption
    {
        /// <summary>On Linux pool, only `TemporaryDisk` is supported; on Windows pool, `OsDisk` and `TemporaryDisk` must be specified.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/batch_pool#disk_encryption_target BatchPool#disk_encryption_target}
        /// </remarks>
        [JsiiProperty(name: "diskEncryptionTarget", typeJson: "{\"primitive\":\"string\"}")]
        public string DiskEncryptionTarget
        {
            get;
            set;
        }
    }
}
