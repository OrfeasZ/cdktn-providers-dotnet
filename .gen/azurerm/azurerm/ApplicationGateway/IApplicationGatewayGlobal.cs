using Amazon.JSII.Runtime.Deputy;

#pragma warning disable CS0672,CS0809,CS1591

namespace azurerm.ApplicationGateway
{
    [JsiiInterface(nativeType: typeof(IApplicationGatewayGlobal), fullyQualifiedName: "azurerm.applicationGateway.ApplicationGatewayGlobal")]
    public interface IApplicationGatewayGlobal
    {
        /// <summary>Whether Application Gateway's Request buffer is enabled.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/application_gateway#request_buffering_enabled ApplicationGateway#request_buffering_enabled}
        /// <para>Type union: either bool or <see cref="Io.Cdktn.IResolvable" /></para>
        /// </remarks>
        [JsiiProperty(name: "requestBufferingEnabled", typeJson: "{\"union\":{\"types\":[{\"primitive\":\"boolean\"},{\"fqn\":\"cdktn.IResolvable\"}]}}")]
        object RequestBufferingEnabled
        {
            get;
        }

        /// <summary>Whether Application Gateway's Response buffer is enabled.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/application_gateway#response_buffering_enabled ApplicationGateway#response_buffering_enabled}
        /// <para>Type union: either bool or <see cref="Io.Cdktn.IResolvable" /></para>
        /// </remarks>
        [JsiiProperty(name: "responseBufferingEnabled", typeJson: "{\"union\":{\"types\":[{\"primitive\":\"boolean\"},{\"fqn\":\"cdktn.IResolvable\"}]}}")]
        object ResponseBufferingEnabled
        {
            get;
        }

        [JsiiTypeProxy(nativeType: typeof(IApplicationGatewayGlobal), fullyQualifiedName: "azurerm.applicationGateway.ApplicationGatewayGlobal")]
        internal sealed class _Proxy : DeputyBase, azurerm.ApplicationGateway.IApplicationGatewayGlobal
        {
            private _Proxy(ByRefValue reference): base(reference)
            {
            }

            /// <summary>Whether Application Gateway's Request buffer is enabled.</summary>
            /// <remarks>
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/application_gateway#request_buffering_enabled ApplicationGateway#request_buffering_enabled}
            /// <para>Type union: either bool or <see cref="Io.Cdktn.IResolvable" /></para>
            /// </remarks>
            [JsiiProperty(name: "requestBufferingEnabled", typeJson: "{\"union\":{\"types\":[{\"primitive\":\"boolean\"},{\"fqn\":\"cdktn.IResolvable\"}]}}")]
            public object RequestBufferingEnabled
            {
                get => GetInstanceProperty<object>()!;
            }

            /// <summary>Whether Application Gateway's Response buffer is enabled.</summary>
            /// <remarks>
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/application_gateway#response_buffering_enabled ApplicationGateway#response_buffering_enabled}
            /// <para>Type union: either bool or <see cref="Io.Cdktn.IResolvable" /></para>
            /// </remarks>
            [JsiiProperty(name: "responseBufferingEnabled", typeJson: "{\"union\":{\"types\":[{\"primitive\":\"boolean\"},{\"fqn\":\"cdktn.IResolvable\"}]}}")]
            public object ResponseBufferingEnabled
            {
                get => GetInstanceProperty<object>()!;
            }
        }
    }
}
