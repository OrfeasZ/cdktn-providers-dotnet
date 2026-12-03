using Amazon.JSII.Runtime.Deputy;

#pragma warning disable CS0672,CS0809,CS1591

namespace azurerm.Iothub
{
    [JsiiByValue(fqn: "azurerm.iothub.IothubCloudToDeviceFeedback")]
    public class IothubCloudToDeviceFeedback : azurerm.Iothub.IIothubCloudToDeviceFeedback
    {
        /// <summary>The lock duration for the feedback queue, specified as an [ISO 8601 timespan duration](https://en.wikipedia.org/wiki/ISO_8601#Durations).</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/iothub#lock_duration Iothub#lock_duration}
        /// </remarks>
        [JsiiOptional]
        [JsiiProperty(name: "lockDuration", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
        public string? LockDuration
        {
            get;
            set;
        }

        /// <summary>The maximum delivery count for the feedback queue.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/iothub#max_delivery_count Iothub#max_delivery_count}
        /// </remarks>
        [JsiiOptional]
        [JsiiProperty(name: "maxDeliveryCount", typeJson: "{\"primitive\":\"number\"}", isOptional: true)]
        public double? MaxDeliveryCount
        {
            get;
            set;
        }

        /// <summary>The retention time for service-bound feedback messages, specified as an [ISO 8601 timespan duration](https://en.wikipedia.org/wiki/ISO_8601#Durations).</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/iothub#time_to_live Iothub#time_to_live}
        /// </remarks>
        [JsiiOptional]
        [JsiiProperty(name: "timeToLive", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
        public string? TimeToLive
        {
            get;
            set;
        }
    }
}
