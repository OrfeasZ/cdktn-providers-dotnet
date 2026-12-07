using Amazon.JSII.Runtime.Deputy;

#pragma warning disable CS0672,CS0809,CS1591

namespace stripe.Provider
{
    [JsiiInterface(nativeType: typeof(IStripeProviderMetronome), fullyQualifiedName: "stripe.provider.StripeProviderMetronome")]
    public interface IStripeProviderMetronome
    {
        /// <summary>HTTPS API origin; defaults to METRONOME_BASE_URL, then https://api.metronome.com.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/stripe/stripe/0.4.0/docs#base_url StripeProvider#base_url}
        /// </remarks>
        [JsiiProperty(name: "baseUrl", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
        [Amazon.JSII.Runtime.Deputy.JsiiOptional]
        string? BaseUrl
        {
            get
            {
                return null;
            }
        }

        /// <summary>PEM CA file; defaults to METRONOME_CA_CERT_FILE.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/stripe/stripe/0.4.0/docs#ca_cert_file StripeProvider#ca_cert_file}
        /// </remarks>
        [JsiiProperty(name: "caCertFile", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
        [Amazon.JSII.Runtime.Deputy.JsiiOptional]
        string? CaCertFile
        {
            get
            {
                return null;
            }
        }

        [JsiiTypeProxy(nativeType: typeof(IStripeProviderMetronome), fullyQualifiedName: "stripe.provider.StripeProviderMetronome")]
        internal sealed class _Proxy : DeputyBase, stripe.Provider.IStripeProviderMetronome
        {
            private _Proxy(ByRefValue reference): base(reference)
            {
            }

            /// <summary>HTTPS API origin; defaults to METRONOME_BASE_URL, then https://api.metronome.com.</summary>
            /// <remarks>
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/stripe/stripe/0.4.0/docs#base_url StripeProvider#base_url}
            /// </remarks>
            [JsiiOptional]
            [JsiiProperty(name: "baseUrl", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
            public string? BaseUrl
            {
                get => GetInstanceProperty<string?>();
            }

            /// <summary>PEM CA file; defaults to METRONOME_CA_CERT_FILE.</summary>
            /// <remarks>
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/stripe/stripe/0.4.0/docs#ca_cert_file StripeProvider#ca_cert_file}
            /// </remarks>
            [JsiiOptional]
            [JsiiProperty(name: "caCertFile", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
            public string? CaCertFile
            {
                get => GetInstanceProperty<string?>();
            }
        }
    }
}
