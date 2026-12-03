using Amazon.JSII.Runtime.Deputy;

#pragma warning disable CS0672,CS0809,CS1591

namespace azurerm.CdnEndpoint
{
    [JsiiInterface(nativeType: typeof(ICdnEndpointGeoFilter), fullyQualifiedName: "azurerm.cdnEndpoint.CdnEndpointGeoFilter")]
    public interface ICdnEndpointGeoFilter
    {
        /// <summary>The Action of the Geo Filter.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/cdn_endpoint#action CdnEndpoint#action}
        /// </remarks>
        [JsiiProperty(name: "action", typeJson: "{\"primitive\":\"string\"}")]
        string Action
        {
            get;
        }

        /// <summary>A List of two letter country codes (e.g. `US`, `GB`) to be associated with this Geo Filter.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/cdn_endpoint#country_codes CdnEndpoint#country_codes}
        /// </remarks>
        [JsiiProperty(name: "countryCodes", typeJson: "{\"collection\":{\"elementtype\":{\"primitive\":\"string\"},\"kind\":\"array\"}}")]
        string[] CountryCodes
        {
            get;
        }

        /// <summary>The relative path applicable to geo filter.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/cdn_endpoint#relative_path CdnEndpoint#relative_path}
        /// </remarks>
        [JsiiProperty(name: "relativePath", typeJson: "{\"primitive\":\"string\"}")]
        string RelativePath
        {
            get;
        }

        [JsiiTypeProxy(nativeType: typeof(ICdnEndpointGeoFilter), fullyQualifiedName: "azurerm.cdnEndpoint.CdnEndpointGeoFilter")]
        internal sealed class _Proxy : DeputyBase, azurerm.CdnEndpoint.ICdnEndpointGeoFilter
        {
            private _Proxy(ByRefValue reference): base(reference)
            {
            }

            /// <summary>The Action of the Geo Filter.</summary>
            /// <remarks>
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/cdn_endpoint#action CdnEndpoint#action}
            /// </remarks>
            [JsiiProperty(name: "action", typeJson: "{\"primitive\":\"string\"}")]
            public string Action
            {
                get => GetInstanceProperty<string>()!;
            }

            /// <summary>A List of two letter country codes (e.g. `US`, `GB`) to be associated with this Geo Filter.</summary>
            /// <remarks>
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/cdn_endpoint#country_codes CdnEndpoint#country_codes}
            /// </remarks>
            [JsiiProperty(name: "countryCodes", typeJson: "{\"collection\":{\"elementtype\":{\"primitive\":\"string\"},\"kind\":\"array\"}}")]
            public string[] CountryCodes
            {
                get => GetInstanceProperty<string[]>()!;
            }

            /// <summary>The relative path applicable to geo filter.</summary>
            /// <remarks>
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/cdn_endpoint#relative_path CdnEndpoint#relative_path}
            /// </remarks>
            [JsiiProperty(name: "relativePath", typeJson: "{\"primitive\":\"string\"}")]
            public string RelativePath
            {
                get => GetInstanceProperty<string>()!;
            }
        }
    }
}
