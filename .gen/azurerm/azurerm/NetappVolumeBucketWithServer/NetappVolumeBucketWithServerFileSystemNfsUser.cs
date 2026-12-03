using Amazon.JSII.Runtime.Deputy;

#pragma warning disable CS0672,CS0809,CS1591

namespace azurerm.NetappVolumeBucketWithServer
{
    #pragma warning disable CS8618

    [JsiiByValue(fqn: "azurerm.netappVolumeBucketWithServer.NetappVolumeBucketWithServerFileSystemNfsUser")]
    public class NetappVolumeBucketWithServerFileSystemNfsUser : azurerm.NetappVolumeBucketWithServer.INetappVolumeBucketWithServerFileSystemNfsUser
    {
        /// <summary>The POSIX group ID used by the bucket when accessing volume data over NFS.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/netapp_volume_bucket_with_server#group_id NetappVolumeBucketWithServer#group_id}
        /// </remarks>
        [JsiiProperty(name: "groupId", typeJson: "{\"primitive\":\"number\"}")]
        public double GroupId
        {
            get;
            set;
        }

        /// <summary>The POSIX user ID used by the bucket when accessing volume data over NFS.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/netapp_volume_bucket_with_server#user_id NetappVolumeBucketWithServer#user_id}
        /// </remarks>
        [JsiiProperty(name: "userId", typeJson: "{\"primitive\":\"number\"}")]
        public double UserId
        {
            get;
            set;
        }
    }
}
