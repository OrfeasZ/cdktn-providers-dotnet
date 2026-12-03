using Amazon.JSII.Runtime.Deputy;

#pragma warning disable CS0672,CS0809,CS1591

namespace azurerm.SharedImageGallery
{
    [JsiiInterface(nativeType: typeof(ISharedImageGallerySharingCommunityGallery), fullyQualifiedName: "azurerm.sharedImageGallery.SharedImageGallerySharingCommunityGallery")]
    public interface ISharedImageGallerySharingCommunityGallery
    {
        /// <summary>The End User Licence Agreement for the Shared Image Gallery.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/shared_image_gallery#eula SharedImageGallery#eula}
        /// </remarks>
        [JsiiProperty(name: "eula", typeJson: "{\"primitive\":\"string\"}")]
        string Eula
        {
            get;
        }

        /// <summary>Prefix of the community public name for the Shared Image Gallery.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/shared_image_gallery#prefix SharedImageGallery#prefix}
        /// </remarks>
        [JsiiProperty(name: "prefix", typeJson: "{\"primitive\":\"string\"}")]
        string Prefix
        {
            get;
        }

        /// <summary>Email of the publisher for the Shared Image Gallery.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/shared_image_gallery#publisher_email SharedImageGallery#publisher_email}
        /// </remarks>
        [JsiiProperty(name: "publisherEmail", typeJson: "{\"primitive\":\"string\"}")]
        string PublisherEmail
        {
            get;
        }

        /// <summary>URI of the publisher for the Shared Image Gallery.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/shared_image_gallery#publisher_uri SharedImageGallery#publisher_uri}
        /// </remarks>
        [JsiiProperty(name: "publisherUri", typeJson: "{\"primitive\":\"string\"}")]
        string PublisherUri
        {
            get;
        }

        [JsiiTypeProxy(nativeType: typeof(ISharedImageGallerySharingCommunityGallery), fullyQualifiedName: "azurerm.sharedImageGallery.SharedImageGallerySharingCommunityGallery")]
        internal sealed class _Proxy : DeputyBase, azurerm.SharedImageGallery.ISharedImageGallerySharingCommunityGallery
        {
            private _Proxy(ByRefValue reference): base(reference)
            {
            }

            /// <summary>The End User Licence Agreement for the Shared Image Gallery.</summary>
            /// <remarks>
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/shared_image_gallery#eula SharedImageGallery#eula}
            /// </remarks>
            [JsiiProperty(name: "eula", typeJson: "{\"primitive\":\"string\"}")]
            public string Eula
            {
                get => GetInstanceProperty<string>()!;
            }

            /// <summary>Prefix of the community public name for the Shared Image Gallery.</summary>
            /// <remarks>
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/shared_image_gallery#prefix SharedImageGallery#prefix}
            /// </remarks>
            [JsiiProperty(name: "prefix", typeJson: "{\"primitive\":\"string\"}")]
            public string Prefix
            {
                get => GetInstanceProperty<string>()!;
            }

            /// <summary>Email of the publisher for the Shared Image Gallery.</summary>
            /// <remarks>
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/shared_image_gallery#publisher_email SharedImageGallery#publisher_email}
            /// </remarks>
            [JsiiProperty(name: "publisherEmail", typeJson: "{\"primitive\":\"string\"}")]
            public string PublisherEmail
            {
                get => GetInstanceProperty<string>()!;
            }

            /// <summary>URI of the publisher for the Shared Image Gallery.</summary>
            /// <remarks>
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/shared_image_gallery#publisher_uri SharedImageGallery#publisher_uri}
            /// </remarks>
            [JsiiProperty(name: "publisherUri", typeJson: "{\"primitive\":\"string\"}")]
            public string PublisherUri
            {
                get => GetInstanceProperty<string>()!;
            }
        }
    }
}
