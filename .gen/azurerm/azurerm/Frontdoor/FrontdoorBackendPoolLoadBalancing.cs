using Amazon.JSII.Runtime.Deputy;

#pragma warning disable CS0672,CS0809,CS1591

namespace azurerm.Frontdoor
{
    #pragma warning disable CS8618

    [JsiiByValue(fqn: "azurerm.frontdoor.FrontdoorBackendPoolLoadBalancing")]
    public class FrontdoorBackendPoolLoadBalancing : azurerm.Frontdoor.IFrontdoorBackendPoolLoadBalancing
    {
        /// <summary>The name of the Load Balancer.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/frontdoor#name Frontdoor#name}
        /// </remarks>
        [JsiiProperty(name: "name", typeJson: "{\"primitive\":\"string\"}")]
        public string Name
        {
            get;
            set;
        }

        /// <summary>The additional latency in milliseconds for probes to fall into the lowest latency bucket.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/frontdoor#additional_latency_milliseconds Frontdoor#additional_latency_milliseconds}
        /// </remarks>
        [JsiiOptional]
        [JsiiProperty(name: "additionalLatencyMilliseconds", typeJson: "{\"primitive\":\"number\"}", isOptional: true)]
        public double? AdditionalLatencyMilliseconds
        {
            get;
            set;
        }

        /// <summary>The number of samples to consider for load balancing decisions.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/frontdoor#sample_size Frontdoor#sample_size}
        /// </remarks>
        [JsiiOptional]
        [JsiiProperty(name: "sampleSize", typeJson: "{\"primitive\":\"number\"}", isOptional: true)]
        public double? SampleSize
        {
            get;
            set;
        }

        /// <summary>The number of samples within the sample period that must succeed.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/frontdoor#successful_samples_required Frontdoor#successful_samples_required}
        /// </remarks>
        [JsiiOptional]
        [JsiiProperty(name: "successfulSamplesRequired", typeJson: "{\"primitive\":\"number\"}", isOptional: true)]
        public double? SuccessfulSamplesRequired
        {
            get;
            set;
        }
    }
}
