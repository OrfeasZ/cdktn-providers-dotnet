using Amazon.JSII.Runtime.Deputy;

#pragma warning disable CS0672,CS0809,CS1591

namespace cloudflare.ZeroTrustGatewaySettings
{
    [JsiiByValue(fqn: "cloudflare.zeroTrustGatewaySettings.ZeroTrustGatewaySettingsSettingsRegions")]
    public class ZeroTrustGatewaySettingsSettingsRegions : cloudflare.ZeroTrustGatewaySettings.IZeroTrustGatewaySettingsSettingsRegions
    {
        /// <summary>Specify certificate settings for Gateway TLS interception. If unset, the Cloudflare Root CA handles interception.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/cloudflare/cloudflare/5.30.0/docs/resources/zero_trust_gateway_settings#certificate ZeroTrustGatewaySettings#certificate}
        /// </remarks>
        [JsiiOptional]
        [JsiiProperty(name: "certificate", typeJson: "{\"fqn\":\"cloudflare.zeroTrustGatewaySettings.ZeroTrustGatewaySettingsSettingsRegionsCertificate\"}", isOptional: true)]
        public cloudflare.ZeroTrustGatewaySettings.IZeroTrustGatewaySettingsSettingsRegionsCertificate? Certificate
        {
            get;
            set;
        }

        /// <summary>Specify whether to inspect encrypted HTTP traffic.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/cloudflare/cloudflare/5.30.0/docs/resources/zero_trust_gateway_settings#tls_decrypt ZeroTrustGatewaySettings#tls_decrypt}
        /// </remarks>
        [JsiiOptional]
        [JsiiProperty(name: "tlsDecrypt", typeJson: "{\"fqn\":\"cloudflare.zeroTrustGatewaySettings.ZeroTrustGatewaySettingsSettingsRegionsTlsDecrypt\"}", isOptional: true)]
        public cloudflare.ZeroTrustGatewaySettings.IZeroTrustGatewaySettingsSettingsRegionsTlsDecrypt? TlsDecrypt
        {
            get;
            set;
        }
    }
}
