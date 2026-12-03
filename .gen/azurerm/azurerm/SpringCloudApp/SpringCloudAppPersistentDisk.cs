using Amazon.JSII.Runtime.Deputy;

#pragma warning disable CS0672,CS0809,CS1591

namespace azurerm.SpringCloudApp
{
    #pragma warning disable CS8618

    [JsiiByValue(fqn: "azurerm.springCloudApp.SpringCloudAppPersistentDisk")]
    public class SpringCloudAppPersistentDisk : azurerm.SpringCloudApp.ISpringCloudAppPersistentDisk
    {
        /// <summary>The size of the persistent disk in GB.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/spring_cloud_app#size_in_gb SpringCloudApp#size_in_gb}
        /// </remarks>
        [JsiiProperty(name: "sizeInGb", typeJson: "{\"primitive\":\"number\"}")]
        public double SizeInGb
        {
            get;
            set;
        }

        /// <summary>The mount path of the persistent disk.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/spring_cloud_app#mount_path SpringCloudApp#mount_path}
        /// </remarks>
        [JsiiOptional]
        [JsiiProperty(name: "mountPath", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
        public string? MountPath
        {
            get;
            set;
        }
    }
}
