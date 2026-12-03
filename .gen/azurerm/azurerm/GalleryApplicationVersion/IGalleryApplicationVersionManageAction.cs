using Amazon.JSII.Runtime.Deputy;

#pragma warning disable CS0672,CS0809,CS1591

namespace azurerm.GalleryApplicationVersion
{
    [JsiiInterface(nativeType: typeof(IGalleryApplicationVersionManageAction), fullyQualifiedName: "azurerm.galleryApplicationVersion.GalleryApplicationVersionManageAction")]
    public interface IGalleryApplicationVersionManageAction
    {
        /// <summary>The command to install the Gallery Application.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/gallery_application_version#install GalleryApplicationVersion#install}
        /// </remarks>
        [JsiiProperty(name: "install", typeJson: "{\"primitive\":\"string\"}")]
        string Install
        {
            get;
        }

        /// <summary>The command to remove the Gallery Application.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/gallery_application_version#remove GalleryApplicationVersion#remove}
        /// </remarks>
        [JsiiProperty(name: "remove", typeJson: "{\"primitive\":\"string\"}")]
        string Remove
        {
            get;
        }

        /// <summary>The command to update the Gallery Application.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/gallery_application_version#update GalleryApplicationVersion#update}
        /// </remarks>
        [JsiiProperty(name: "update", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
        [Amazon.JSII.Runtime.Deputy.JsiiOptional]
        string? Update
        {
            get
            {
                return null;
            }
        }

        [JsiiTypeProxy(nativeType: typeof(IGalleryApplicationVersionManageAction), fullyQualifiedName: "azurerm.galleryApplicationVersion.GalleryApplicationVersionManageAction")]
        internal sealed class _Proxy : DeputyBase, azurerm.GalleryApplicationVersion.IGalleryApplicationVersionManageAction
        {
            private _Proxy(ByRefValue reference): base(reference)
            {
            }

            /// <summary>The command to install the Gallery Application.</summary>
            /// <remarks>
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/gallery_application_version#install GalleryApplicationVersion#install}
            /// </remarks>
            [JsiiProperty(name: "install", typeJson: "{\"primitive\":\"string\"}")]
            public string Install
            {
                get => GetInstanceProperty<string>()!;
            }

            /// <summary>The command to remove the Gallery Application.</summary>
            /// <remarks>
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/gallery_application_version#remove GalleryApplicationVersion#remove}
            /// </remarks>
            [JsiiProperty(name: "remove", typeJson: "{\"primitive\":\"string\"}")]
            public string Remove
            {
                get => GetInstanceProperty<string>()!;
            }

            /// <summary>The command to update the Gallery Application.</summary>
            /// <remarks>
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/gallery_application_version#update GalleryApplicationVersion#update}
            /// </remarks>
            [JsiiOptional]
            [JsiiProperty(name: "update", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
            public string? Update
            {
                get => GetInstanceProperty<string?>();
            }
        }
    }
}
