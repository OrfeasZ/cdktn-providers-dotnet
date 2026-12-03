using Amazon.JSII.Runtime.Deputy;

#pragma warning disable CS0672,CS0809,CS1591

namespace azurerm.GalleryApplicationVersion
{
    [JsiiInterface(nativeType: typeof(IGalleryApplicationVersionSource), fullyQualifiedName: "azurerm.galleryApplicationVersion.GalleryApplicationVersionSource")]
    public interface IGalleryApplicationVersionSource
    {
        /// <summary>The Storage Blob URI of the source application package.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/gallery_application_version#media_link GalleryApplicationVersion#media_link}
        /// </remarks>
        [JsiiProperty(name: "mediaLink", typeJson: "{\"primitive\":\"string\"}")]
        string MediaLink
        {
            get;
        }

        /// <summary>The Storage Blob URI of the default configuration.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/gallery_application_version#default_configuration_link GalleryApplicationVersion#default_configuration_link}
        /// </remarks>
        [JsiiProperty(name: "defaultConfigurationLink", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
        [Amazon.JSII.Runtime.Deputy.JsiiOptional]
        string? DefaultConfigurationLink
        {
            get
            {
                return null;
            }
        }

        [JsiiTypeProxy(nativeType: typeof(IGalleryApplicationVersionSource), fullyQualifiedName: "azurerm.galleryApplicationVersion.GalleryApplicationVersionSource")]
        internal sealed class _Proxy : DeputyBase, azurerm.GalleryApplicationVersion.IGalleryApplicationVersionSource
        {
            private _Proxy(ByRefValue reference): base(reference)
            {
            }

            /// <summary>The Storage Blob URI of the source application package.</summary>
            /// <remarks>
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/gallery_application_version#media_link GalleryApplicationVersion#media_link}
            /// </remarks>
            [JsiiProperty(name: "mediaLink", typeJson: "{\"primitive\":\"string\"}")]
            public string MediaLink
            {
                get => GetInstanceProperty<string>()!;
            }

            /// <summary>The Storage Blob URI of the default configuration.</summary>
            /// <remarks>
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/gallery_application_version#default_configuration_link GalleryApplicationVersion#default_configuration_link}
            /// </remarks>
            [JsiiOptional]
            [JsiiProperty(name: "defaultConfigurationLink", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
            public string? DefaultConfigurationLink
            {
                get => GetInstanceProperty<string?>();
            }
        }
    }
}
