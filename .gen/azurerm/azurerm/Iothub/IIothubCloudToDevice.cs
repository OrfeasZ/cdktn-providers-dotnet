using Amazon.JSII.Runtime.Deputy;

#pragma warning disable CS0672,CS0809,CS1591

namespace azurerm.Iothub
{
    [JsiiInterface(nativeType: typeof(IIothubCloudToDevice), fullyQualifiedName: "azurerm.iothub.IothubCloudToDevice")]
    public interface IIothubCloudToDevice
    {
        /// <summary>The default time to live for cloud-to-device messages, specified as an [ISO 8601 timespan duration](https://en.wikipedia.org/wiki/ISO_8601#Durations).</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/iothub#default_ttl Iothub#default_ttl}
        /// </remarks>
        [JsiiProperty(name: "defaultTtl", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
        [Amazon.JSII.Runtime.Deputy.JsiiOptional]
        string? DefaultTtl
        {
            get
            {
                return null;
            }
        }

        /// <summary>feedback block.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/iothub#feedback Iothub#feedback}
        /// <para>Type union: either <see cref="Io.Cdktn.IResolvable" /> or (<see cref="azurerm.Iothub.IIothubCloudToDeviceFeedback" />)[]</para>
        /// </remarks>
        [JsiiProperty(name: "feedback", typeJson: "{\"union\":{\"types\":[{\"fqn\":\"cdktn.IResolvable\"},{\"collection\":{\"elementtype\":{\"fqn\":\"azurerm.iothub.IothubCloudToDeviceFeedback\"},\"kind\":\"array\"}}]}}", isOptional: true)]
        [Amazon.JSII.Runtime.Deputy.JsiiOptional]
        object? Feedback
        {
            get
            {
                return null;
            }
        }

        /// <summary>The maximum delivery count for cloud-to-device per-device queues.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/iothub#max_delivery_count Iothub#max_delivery_count}
        /// </remarks>
        [JsiiProperty(name: "maxDeliveryCount", typeJson: "{\"primitive\":\"number\"}", isOptional: true)]
        [Amazon.JSII.Runtime.Deputy.JsiiOptional]
        double? MaxDeliveryCount
        {
            get
            {
                return null;
            }
        }

        [JsiiTypeProxy(nativeType: typeof(IIothubCloudToDevice), fullyQualifiedName: "azurerm.iothub.IothubCloudToDevice")]
        internal sealed class _Proxy : DeputyBase, azurerm.Iothub.IIothubCloudToDevice
        {
            private _Proxy(ByRefValue reference): base(reference)
            {
            }

            /// <summary>The default time to live for cloud-to-device messages, specified as an [ISO 8601 timespan duration](https://en.wikipedia.org/wiki/ISO_8601#Durations).</summary>
            /// <remarks>
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/iothub#default_ttl Iothub#default_ttl}
            /// </remarks>
            [JsiiOptional]
            [JsiiProperty(name: "defaultTtl", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
            public string? DefaultTtl
            {
                get => GetInstanceProperty<string?>();
            }

            /// <summary>feedback block.</summary>
            /// <remarks>
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/iothub#feedback Iothub#feedback}
            /// <para>Type union: either <see cref="Io.Cdktn.IResolvable" /> or (<see cref="azurerm.Iothub.IIothubCloudToDeviceFeedback" />)[]</para>
            /// </remarks>
            [JsiiOptional]
            [JsiiProperty(name: "feedback", typeJson: "{\"union\":{\"types\":[{\"fqn\":\"cdktn.IResolvable\"},{\"collection\":{\"elementtype\":{\"fqn\":\"azurerm.iothub.IothubCloudToDeviceFeedback\"},\"kind\":\"array\"}}]}}", isOptional: true)]
            public object? Feedback
            {
                get => GetInstanceProperty<object?>();
            }

            /// <summary>The maximum delivery count for cloud-to-device per-device queues.</summary>
            /// <remarks>
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/iothub#max_delivery_count Iothub#max_delivery_count}
            /// </remarks>
            [JsiiOptional]
            [JsiiProperty(name: "maxDeliveryCount", typeJson: "{\"primitive\":\"number\"}", isOptional: true)]
            public double? MaxDeliveryCount
            {
                get => GetInstanceProperty<double?>();
            }
        }
    }
}
