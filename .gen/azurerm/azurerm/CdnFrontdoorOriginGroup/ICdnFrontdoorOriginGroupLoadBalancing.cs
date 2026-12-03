using Amazon.JSII.Runtime.Deputy;

#pragma warning disable CS0672,CS0809,CS1591

namespace azurerm.CdnFrontdoorOriginGroup
{
    [JsiiInterface(nativeType: typeof(ICdnFrontdoorOriginGroupLoadBalancing), fullyQualifiedName: "azurerm.cdnFrontdoorOriginGroup.CdnFrontdoorOriginGroupLoadBalancing")]
    public interface ICdnFrontdoorOriginGroupLoadBalancing
    {
        /// <summary>The additional latency in milliseconds for probes to fall into the lowest latency bucket.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/cdn_frontdoor_origin_group#additional_latency_in_milliseconds CdnFrontdoorOriginGroup#additional_latency_in_milliseconds}
        /// </remarks>
        [JsiiProperty(name: "additionalLatencyInMilliseconds", typeJson: "{\"primitive\":\"number\"}", isOptional: true)]
        [Amazon.JSII.Runtime.Deputy.JsiiOptional]
        double? AdditionalLatencyInMilliseconds
        {
            get
            {
                return null;
            }
        }

        /// <summary>The number of samples to consider for load balancing decisions.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/cdn_frontdoor_origin_group#sample_size CdnFrontdoorOriginGroup#sample_size}
        /// </remarks>
        [JsiiProperty(name: "sampleSize", typeJson: "{\"primitive\":\"number\"}", isOptional: true)]
        [Amazon.JSII.Runtime.Deputy.JsiiOptional]
        double? SampleSize
        {
            get
            {
                return null;
            }
        }

        /// <summary>The number of samples within the sample period that must succeed.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/cdn_frontdoor_origin_group#successful_samples_required CdnFrontdoorOriginGroup#successful_samples_required}
        /// </remarks>
        [JsiiProperty(name: "successfulSamplesRequired", typeJson: "{\"primitive\":\"number\"}", isOptional: true)]
        [Amazon.JSII.Runtime.Deputy.JsiiOptional]
        double? SuccessfulSamplesRequired
        {
            get
            {
                return null;
            }
        }

        [JsiiTypeProxy(nativeType: typeof(ICdnFrontdoorOriginGroupLoadBalancing), fullyQualifiedName: "azurerm.cdnFrontdoorOriginGroup.CdnFrontdoorOriginGroupLoadBalancing")]
        internal sealed class _Proxy : DeputyBase, azurerm.CdnFrontdoorOriginGroup.ICdnFrontdoorOriginGroupLoadBalancing
        {
            private _Proxy(ByRefValue reference): base(reference)
            {
            }

            /// <summary>The additional latency in milliseconds for probes to fall into the lowest latency bucket.</summary>
            /// <remarks>
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/cdn_frontdoor_origin_group#additional_latency_in_milliseconds CdnFrontdoorOriginGroup#additional_latency_in_milliseconds}
            /// </remarks>
            [JsiiOptional]
            [JsiiProperty(name: "additionalLatencyInMilliseconds", typeJson: "{\"primitive\":\"number\"}", isOptional: true)]
            public double? AdditionalLatencyInMilliseconds
            {
                get => GetInstanceProperty<double?>();
            }

            /// <summary>The number of samples to consider for load balancing decisions.</summary>
            /// <remarks>
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/cdn_frontdoor_origin_group#sample_size CdnFrontdoorOriginGroup#sample_size}
            /// </remarks>
            [JsiiOptional]
            [JsiiProperty(name: "sampleSize", typeJson: "{\"primitive\":\"number\"}", isOptional: true)]
            public double? SampleSize
            {
                get => GetInstanceProperty<double?>();
            }

            /// <summary>The number of samples within the sample period that must succeed.</summary>
            /// <remarks>
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/cdn_frontdoor_origin_group#successful_samples_required CdnFrontdoorOriginGroup#successful_samples_required}
            /// </remarks>
            [JsiiOptional]
            [JsiiProperty(name: "successfulSamplesRequired", typeJson: "{\"primitive\":\"number\"}", isOptional: true)]
            public double? SuccessfulSamplesRequired
            {
                get => GetInstanceProperty<double?>();
            }
        }
    }
}
