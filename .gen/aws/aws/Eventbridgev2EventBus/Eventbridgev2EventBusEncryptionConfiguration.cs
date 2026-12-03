using Amazon.JSII.Runtime.Deputy;

#pragma warning disable CS0672,CS0809,CS1591

namespace aws.Eventbridgev2EventBus
{
    [JsiiByValue(fqn: "aws.eventbridgev2EventBus.Eventbridgev2EventBusEncryptionConfiguration")]
    public class Eventbridgev2EventBusEncryptionConfiguration : aws.Eventbridgev2EventBus.IEventbridgev2EventBusEncryptionConfiguration
    {
        /// <summary>Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/aws/6.75.0/docs/resources/eventbridgev2_event_bus#kms_key_identifier Eventbridgev2EventBus#kms_key_identifier}.</summary>
        [JsiiOptional]
        [JsiiProperty(name: "kmsKeyIdentifier", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
        public string? KmsKeyIdentifier
        {
            get;
            set;
        }
    }
}
