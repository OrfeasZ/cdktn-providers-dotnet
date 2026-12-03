using Amazon.JSII.Runtime.Deputy;

#pragma warning disable CS0672,CS0809,CS1591

namespace azurerm.Frontdoor
{
    [JsiiInterface(nativeType: typeof(IFrontdoorBackendPoolSettings), fullyQualifiedName: "azurerm.frontdoor.FrontdoorBackendPoolSettings")]
    public interface IFrontdoorBackendPoolSettings
    {
        /// <summary>Enforce certificate name check on `HTTPS` requests to all backend pools, this setting will have no effect on `HTTP` requests.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/frontdoor#enforce_backend_pools_certificate_name_check Frontdoor#enforce_backend_pools_certificate_name_check}
        /// <para>Type union: either bool or <see cref="Io.Cdktn.IResolvable" /></para>
        /// </remarks>
        [JsiiProperty(name: "enforceBackendPoolsCertificateNameCheck", typeJson: "{\"union\":{\"types\":[{\"primitive\":\"boolean\"},{\"fqn\":\"cdktn.IResolvable\"}]}}")]
        object EnforceBackendPoolsCertificateNameCheck
        {
            get;
        }

        /// <summary>The send and receive timeout on forwarding request to the backend.</summary>
        /// <remarks>
        /// When the timeout is reached, the request fails and returns.
        ///
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/frontdoor#backend_pools_send_receive_timeout_seconds Frontdoor#backend_pools_send_receive_timeout_seconds}
        /// </remarks>
        [JsiiProperty(name: "backendPoolsSendReceiveTimeoutSeconds", typeJson: "{\"primitive\":\"number\"}", isOptional: true)]
        [Amazon.JSII.Runtime.Deputy.JsiiOptional]
        double? BackendPoolsSendReceiveTimeoutSeconds
        {
            get
            {
                return null;
            }
        }

        [JsiiTypeProxy(nativeType: typeof(IFrontdoorBackendPoolSettings), fullyQualifiedName: "azurerm.frontdoor.FrontdoorBackendPoolSettings")]
        internal sealed class _Proxy : DeputyBase, azurerm.Frontdoor.IFrontdoorBackendPoolSettings
        {
            private _Proxy(ByRefValue reference): base(reference)
            {
            }

            /// <summary>Enforce certificate name check on `HTTPS` requests to all backend pools, this setting will have no effect on `HTTP` requests.</summary>
            /// <remarks>
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/frontdoor#enforce_backend_pools_certificate_name_check Frontdoor#enforce_backend_pools_certificate_name_check}
            /// <para>Type union: either bool or <see cref="Io.Cdktn.IResolvable" /></para>
            /// </remarks>
            [JsiiProperty(name: "enforceBackendPoolsCertificateNameCheck", typeJson: "{\"union\":{\"types\":[{\"primitive\":\"boolean\"},{\"fqn\":\"cdktn.IResolvable\"}]}}")]
            public object EnforceBackendPoolsCertificateNameCheck
            {
                get => GetInstanceProperty<object>()!;
            }

            /// <summary>The send and receive timeout on forwarding request to the backend.</summary>
            /// <remarks>
            /// When the timeout is reached, the request fails and returns.
            ///
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/frontdoor#backend_pools_send_receive_timeout_seconds Frontdoor#backend_pools_send_receive_timeout_seconds}
            /// </remarks>
            [JsiiOptional]
            [JsiiProperty(name: "backendPoolsSendReceiveTimeoutSeconds", typeJson: "{\"primitive\":\"number\"}", isOptional: true)]
            public double? BackendPoolsSendReceiveTimeoutSeconds
            {
                get => GetInstanceProperty<double?>();
            }
        }
    }
}
