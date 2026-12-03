using Amazon.JSII.Runtime.Deputy;

#pragma warning disable CS0672,CS0809,CS1591

namespace aws.Eventbridgev2EventBus
{
    [JsiiInterface(nativeType: typeof(IEventbridgev2EventBusEncryptionConfiguration), fullyQualifiedName: "aws.eventbridgev2EventBus.Eventbridgev2EventBusEncryptionConfiguration")]
    public interface IEventbridgev2EventBusEncryptionConfiguration
    {
        /// <summary>Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/aws/6.75.0/docs/resources/eventbridgev2_event_bus#kms_key_identifier Eventbridgev2EventBus#kms_key_identifier}.</summary>
        [JsiiProperty(name: "kmsKeyIdentifier", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
        [Amazon.JSII.Runtime.Deputy.JsiiOptional]
        string? KmsKeyIdentifier
        {
            get
            {
                return null;
            }
        }

        [JsiiTypeProxy(nativeType: typeof(IEventbridgev2EventBusEncryptionConfiguration), fullyQualifiedName: "aws.eventbridgev2EventBus.Eventbridgev2EventBusEncryptionConfiguration")]
        internal sealed class _Proxy : DeputyBase, aws.Eventbridgev2EventBus.IEventbridgev2EventBusEncryptionConfiguration
        {
            private _Proxy(ByRefValue reference): base(reference)
            {
            }

            /// <summary>Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/aws/6.75.0/docs/resources/eventbridgev2_event_bus#kms_key_identifier Eventbridgev2EventBus#kms_key_identifier}.</summary>
            [JsiiOptional]
            [JsiiProperty(name: "kmsKeyIdentifier", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
            public string? KmsKeyIdentifier
            {
                get => GetInstanceProperty<string?>();
            }
        }
    }
}
