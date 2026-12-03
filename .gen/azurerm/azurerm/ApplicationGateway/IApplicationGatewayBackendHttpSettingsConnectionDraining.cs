using Amazon.JSII.Runtime.Deputy;

#pragma warning disable CS0672,CS0809,CS1591

namespace azurerm.ApplicationGateway
{
    [JsiiInterface(nativeType: typeof(IApplicationGatewayBackendHttpSettingsConnectionDraining), fullyQualifiedName: "azurerm.applicationGateway.ApplicationGatewayBackendHttpSettingsConnectionDraining")]
    public interface IApplicationGatewayBackendHttpSettingsConnectionDraining
    {
        /// <summary>The number of seconds connection draining is active.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/application_gateway#drain_timeout_sec ApplicationGateway#drain_timeout_sec}
        /// </remarks>
        [JsiiProperty(name: "drainTimeoutSec", typeJson: "{\"primitive\":\"number\"}")]
        double DrainTimeoutSec
        {
            get;
        }

        /// <summary>If connection draining is enabled.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/application_gateway#enabled ApplicationGateway#enabled}
        /// <para>Type union: either bool or <see cref="Io.Cdktn.IResolvable" /></para>
        /// </remarks>
        [JsiiProperty(name: "enabled", typeJson: "{\"union\":{\"types\":[{\"primitive\":\"boolean\"},{\"fqn\":\"cdktn.IResolvable\"}]}}")]
        object Enabled
        {
            get;
        }

        [JsiiTypeProxy(nativeType: typeof(IApplicationGatewayBackendHttpSettingsConnectionDraining), fullyQualifiedName: "azurerm.applicationGateway.ApplicationGatewayBackendHttpSettingsConnectionDraining")]
        internal sealed class _Proxy : DeputyBase, azurerm.ApplicationGateway.IApplicationGatewayBackendHttpSettingsConnectionDraining
        {
            private _Proxy(ByRefValue reference): base(reference)
            {
            }

            /// <summary>The number of seconds connection draining is active.</summary>
            /// <remarks>
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/application_gateway#drain_timeout_sec ApplicationGateway#drain_timeout_sec}
            /// </remarks>
            [JsiiProperty(name: "drainTimeoutSec", typeJson: "{\"primitive\":\"number\"}")]
            public double DrainTimeoutSec
            {
                get => GetInstanceProperty<double>()!;
            }

            /// <summary>If connection draining is enabled.</summary>
            /// <remarks>
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/application_gateway#enabled ApplicationGateway#enabled}
            /// <para>Type union: either bool or <see cref="Io.Cdktn.IResolvable" /></para>
            /// </remarks>
            [JsiiProperty(name: "enabled", typeJson: "{\"union\":{\"types\":[{\"primitive\":\"boolean\"},{\"fqn\":\"cdktn.IResolvable\"}]}}")]
            public object Enabled
            {
                get => GetInstanceProperty<object>()!;
            }
        }
    }
}
