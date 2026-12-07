using Amazon.JSII.Runtime.Deputy;

#pragma warning disable CS0672,CS0809,CS1591

namespace stripe.Provider
{
    [JsiiByValue(fqn: "stripe.provider.StripeProviderMetronome")]
    public class StripeProviderMetronome : stripe.Provider.IStripeProviderMetronome
    {
        /// <summary>HTTPS API origin; defaults to METRONOME_BASE_URL, then https://api.metronome.com.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/stripe/stripe/0.4.0/docs#base_url StripeProvider#base_url}
        /// </remarks>
        [JsiiOptional]
        [JsiiProperty(name: "baseUrl", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
        public string? BaseUrl
        {
            get;
            set;
        }

        /// <summary>PEM CA file; defaults to METRONOME_CA_CERT_FILE.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/stripe/stripe/0.4.0/docs#ca_cert_file StripeProvider#ca_cert_file}
        /// </remarks>
        [JsiiOptional]
        [JsiiProperty(name: "caCertFile", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
        public string? CaCertFile
        {
            get;
            set;
        }
    }
}
