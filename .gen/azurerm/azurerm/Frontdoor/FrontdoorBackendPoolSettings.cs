using Amazon.JSII.Runtime.Deputy;

#pragma warning disable CS0672,CS0809,CS1591

namespace azurerm.Frontdoor
{
    #pragma warning disable CS8618

    [JsiiByValue(fqn: "azurerm.frontdoor.FrontdoorBackendPoolSettings")]
    public class FrontdoorBackendPoolSettings : azurerm.Frontdoor.IFrontdoorBackendPoolSettings
    {
        private object _enforceBackendPoolsCertificateNameCheck;

        /// <summary>Enforce certificate name check on `HTTPS` requests to all backend pools, this setting will have no effect on `HTTP` requests.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/frontdoor#enforce_backend_pools_certificate_name_check Frontdoor#enforce_backend_pools_certificate_name_check}
        /// <para>Type union: either bool or <see cref="Io.Cdktn.IResolvable" /></para>
        /// </remarks>
        [JsiiProperty(name: "enforceBackendPoolsCertificateNameCheck", typeJson: "{\"union\":{\"types\":[{\"primitive\":\"boolean\"},{\"fqn\":\"cdktn.IResolvable\"}]}}")]
        public object EnforceBackendPoolsCertificateNameCheck
        {
            get => _enforceBackendPoolsCertificateNameCheck;
            set
            {
                if (Amazon.JSII.Runtime.Configuration.RuntimeTypeChecking)
                {
                    switch (value)
                    {
                        case bool cast_cd4240:
                            break;
                        case Io.Cdktn.IResolvable cast_cd4240:
                            break;
                        case Amazon.JSII.Runtime.Deputy.AnonymousObject cast_cd4240:
                            // Not enough information to type-check...
                            break;
                        case null:
                            throw new System.ArgumentException($"Expected {nameof(value)} to be one of: bool, {typeof(Io.Cdktn.IResolvable).FullName}; received null", nameof(value));
                        default:
                            throw new System.ArgumentException($"Expected {nameof(value)} to be one of: bool, {typeof(Io.Cdktn.IResolvable).FullName}; received {value.GetType().FullName}", nameof(value));
                    }
                }
                _enforceBackendPoolsCertificateNameCheck = value;
            }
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
            get;
            set;
        }
    }
}
