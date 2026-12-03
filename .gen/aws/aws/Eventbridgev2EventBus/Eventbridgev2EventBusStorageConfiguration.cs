using Amazon.JSII.Runtime.Deputy;

#pragma warning disable CS0672,CS0809,CS1591

namespace aws.Eventbridgev2EventBus
{
    [JsiiByValue(fqn: "aws.eventbridgev2EventBus.Eventbridgev2EventBusStorageConfiguration")]
    public class Eventbridgev2EventBusStorageConfiguration : aws.Eventbridgev2EventBus.IEventbridgev2EventBusStorageConfiguration
    {
        /// <summary>Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/aws/6.75.0/docs/resources/eventbridgev2_event_bus#retention_period_in_days Eventbridgev2EventBus#retention_period_in_days}.</summary>
        [JsiiOptional]
        [JsiiProperty(name: "retentionPeriodInDays", typeJson: "{\"primitive\":\"number\"}", isOptional: true)]
        public double? RetentionPeriodInDays
        {
            get;
            set;
        }
    }
}
