using Amazon.JSII.Runtime.Deputy;

#pragma warning disable CS0672,CS0809,CS1591

namespace azurerm.NetappVolumeBucket
{
    #pragma warning disable CS8618

    [JsiiByValue(fqn: "azurerm.netappVolumeBucket.NetappVolumeBucketFileSystemNfsUser")]
    public class NetappVolumeBucketFileSystemNfsUser : azurerm.NetappVolumeBucket.INetappVolumeBucketFileSystemNfsUser
    {
        /// <summary>The POSIX group ID used by the bucket when accessing volume data over NFS.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/netapp_volume_bucket#group_id NetappVolumeBucket#group_id}
        /// </remarks>
        [JsiiProperty(name: "groupId", typeJson: "{\"primitive\":\"number\"}")]
        public double GroupId
        {
            get;
            set;
        }

        /// <summary>The POSIX user ID used by the bucket when accessing volume data over NFS.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/netapp_volume_bucket#user_id NetappVolumeBucket#user_id}
        /// </remarks>
        [JsiiProperty(name: "userId", typeJson: "{\"primitive\":\"number\"}")]
        public double UserId
        {
            get;
            set;
        }
    }
}
