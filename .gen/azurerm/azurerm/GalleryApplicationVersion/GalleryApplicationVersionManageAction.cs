using Amazon.JSII.Runtime.Deputy;

#pragma warning disable CS0672,CS0809,CS1591

namespace azurerm.GalleryApplicationVersion
{
    #pragma warning disable CS8618

    [JsiiByValue(fqn: "azurerm.galleryApplicationVersion.GalleryApplicationVersionManageAction")]
    public class GalleryApplicationVersionManageAction : azurerm.GalleryApplicationVersion.IGalleryApplicationVersionManageAction
    {
        /// <summary>The command to install the Gallery Application.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/gallery_application_version#install GalleryApplicationVersion#install}
        /// </remarks>
        [JsiiProperty(name: "install", typeJson: "{\"primitive\":\"string\"}")]
        public string Install
        {
            get;
            set;
        }

        /// <summary>The command to remove the Gallery Application.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/gallery_application_version#remove GalleryApplicationVersion#remove}
        /// </remarks>
        [JsiiProperty(name: "remove", typeJson: "{\"primitive\":\"string\"}")]
        public string Remove
        {
            get;
            set;
        }

        /// <summary>The command to update the Gallery Application.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/gallery_application_version#update GalleryApplicationVersion#update}
        /// </remarks>
        [JsiiOptional]
        [JsiiProperty(name: "update", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
        public string? Update
        {
            get;
            set;
        }
    }
}
