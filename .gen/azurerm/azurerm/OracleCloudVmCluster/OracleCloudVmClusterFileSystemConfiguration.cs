using Amazon.JSII.Runtime.Deputy;

#pragma warning disable CS0672,CS0809,CS1591

namespace azurerm.OracleCloudVmCluster
{
    [JsiiByValue(fqn: "azurerm.oracleCloudVmCluster.OracleCloudVmClusterFileSystemConfiguration")]
    public class OracleCloudVmClusterFileSystemConfiguration : azurerm.OracleCloudVmCluster.IOracleCloudVmClusterFileSystemConfiguration
    {
        /// <summary>The mount path of the file system.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/oracle_cloud_vm_cluster#mount_point OracleCloudVmCluster#mount_point}
        /// </remarks>
        [JsiiOptional]
        [JsiiProperty(name: "mountPoint", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
        public string? MountPoint
        {
            get;
            set;
        }

        /// <summary>The size of the Virtual Machine's file system.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/oracle_cloud_vm_cluster#size_in_gb OracleCloudVmCluster#size_in_gb}
        /// </remarks>
        [JsiiOptional]
        [JsiiProperty(name: "sizeInGb", typeJson: "{\"primitive\":\"number\"}", isOptional: true)]
        public double? SizeInGb
        {
            get;
            set;
        }
    }
}
