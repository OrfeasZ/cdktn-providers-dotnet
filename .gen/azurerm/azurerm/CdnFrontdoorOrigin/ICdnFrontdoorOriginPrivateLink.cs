using Amazon.JSII.Runtime.Deputy;

#pragma warning disable CS0672,CS0809,CS1591

namespace azurerm.CdnFrontdoorOrigin
{
    [JsiiInterface(nativeType: typeof(ICdnFrontdoorOriginPrivateLink), fullyQualifiedName: "azurerm.cdnFrontdoorOrigin.CdnFrontdoorOriginPrivateLink")]
    public interface ICdnFrontdoorOriginPrivateLink
    {
        /// <summary>The Azure Region in which to provision the resource.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/cdn_frontdoor_origin#location CdnFrontdoorOrigin#location}
        /// </remarks>
        [JsiiProperty(name: "location", typeJson: "{\"primitive\":\"string\"}")]
        string Location
        {
            get;
        }

        /// <summary>The ID of the Azure Resource to connect to via the Private Link.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/cdn_frontdoor_origin#private_link_target_id CdnFrontdoorOrigin#private_link_target_id}
        /// </remarks>
        [JsiiProperty(name: "privateLinkTargetId", typeJson: "{\"primitive\":\"string\"}")]
        string PrivateLinkTargetId
        {
            get;
        }

        /// <summary>The request message that will be submitted to the `private_link_target_id` when requesting the Private Link endpoint connection.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/cdn_frontdoor_origin#request_message CdnFrontdoorOrigin#request_message}
        /// </remarks>
        [JsiiProperty(name: "requestMessage", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
        [Amazon.JSII.Runtime.Deputy.JsiiOptional]
        string? RequestMessage
        {
            get
            {
                return null;
            }
        }

        /// <summary>The type of target for this Private Link Endpoint.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/cdn_frontdoor_origin#target_type CdnFrontdoorOrigin#target_type}
        /// </remarks>
        [JsiiProperty(name: "targetType", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
        [Amazon.JSII.Runtime.Deputy.JsiiOptional]
        string? TargetType
        {
            get
            {
                return null;
            }
        }

        [JsiiTypeProxy(nativeType: typeof(ICdnFrontdoorOriginPrivateLink), fullyQualifiedName: "azurerm.cdnFrontdoorOrigin.CdnFrontdoorOriginPrivateLink")]
        internal sealed class _Proxy : DeputyBase, azurerm.CdnFrontdoorOrigin.ICdnFrontdoorOriginPrivateLink
        {
            private _Proxy(ByRefValue reference): base(reference)
            {
            }

            /// <summary>The Azure Region in which to provision the resource.</summary>
            /// <remarks>
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/cdn_frontdoor_origin#location CdnFrontdoorOrigin#location}
            /// </remarks>
            [JsiiProperty(name: "location", typeJson: "{\"primitive\":\"string\"}")]
            public string Location
            {
                get => GetInstanceProperty<string>()!;
            }

            /// <summary>The ID of the Azure Resource to connect to via the Private Link.</summary>
            /// <remarks>
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/cdn_frontdoor_origin#private_link_target_id CdnFrontdoorOrigin#private_link_target_id}
            /// </remarks>
            [JsiiProperty(name: "privateLinkTargetId", typeJson: "{\"primitive\":\"string\"}")]
            public string PrivateLinkTargetId
            {
                get => GetInstanceProperty<string>()!;
            }

            /// <summary>The request message that will be submitted to the `private_link_target_id` when requesting the Private Link endpoint connection.</summary>
            /// <remarks>
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/cdn_frontdoor_origin#request_message CdnFrontdoorOrigin#request_message}
            /// </remarks>
            [JsiiOptional]
            [JsiiProperty(name: "requestMessage", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
            public string? RequestMessage
            {
                get => GetInstanceProperty<string?>();
            }

            /// <summary>The type of target for this Private Link Endpoint.</summary>
            /// <remarks>
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/cdn_frontdoor_origin#target_type CdnFrontdoorOrigin#target_type}
            /// </remarks>
            [JsiiOptional]
            [JsiiProperty(name: "targetType", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
            public string? TargetType
            {
                get => GetInstanceProperty<string?>();
            }
        }
    }
}
