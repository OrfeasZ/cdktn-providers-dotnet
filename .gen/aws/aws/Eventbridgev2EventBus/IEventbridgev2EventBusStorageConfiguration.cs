using Amazon.JSII.Runtime.Deputy;

#pragma warning disable CS0672,CS0809,CS1591

namespace aws.Eventbridgev2EventBus
{
    [JsiiInterface(nativeType: typeof(IEventbridgev2EventBusStorageConfiguration), fullyQualifiedName: "aws.eventbridgev2EventBus.Eventbridgev2EventBusStorageConfiguration")]
    public interface IEventbridgev2EventBusStorageConfiguration
    {
        /// <summary>Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/aws/6.75.0/docs/resources/eventbridgev2_event_bus#retention_period_in_days Eventbridgev2EventBus#retention_period_in_days}.</summary>
        [JsiiProperty(name: "retentionPeriodInDays", typeJson: "{\"primitive\":\"number\"}", isOptional: true)]
        [Amazon.JSII.Runtime.Deputy.JsiiOptional]
        double? RetentionPeriodInDays
        {
            get
            {
                return null;
            }
        }

        [JsiiTypeProxy(nativeType: typeof(IEventbridgev2EventBusStorageConfiguration), fullyQualifiedName: "aws.eventbridgev2EventBus.Eventbridgev2EventBusStorageConfiguration")]
        internal sealed class _Proxy : DeputyBase, aws.Eventbridgev2EventBus.IEventbridgev2EventBusStorageConfiguration
        {
            private _Proxy(ByRefValue reference): base(reference)
            {
            }

            /// <summary>Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/aws/6.75.0/docs/resources/eventbridgev2_event_bus#retention_period_in_days Eventbridgev2EventBus#retention_period_in_days}.</summary>
            [JsiiOptional]
            [JsiiProperty(name: "retentionPeriodInDays", typeJson: "{\"primitive\":\"number\"}", isOptional: true)]
            public double? RetentionPeriodInDays
            {
                get => GetInstanceProperty<double?>();
            }
        }
    }
}
