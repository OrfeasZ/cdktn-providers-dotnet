using Amazon.JSII.Runtime.Deputy;

#pragma warning disable CS0672,CS0809,CS1591

namespace cloudflare.ZeroTrustGatewaySettings
{
    [JsiiInterface(nativeType: typeof(IZeroTrustGatewaySettingsSettingsRegions), fullyQualifiedName: "cloudflare.zeroTrustGatewaySettings.ZeroTrustGatewaySettingsSettingsRegions")]
    public interface IZeroTrustGatewaySettingsSettingsRegions
    {
        /// <summary>Specify certificate settings for Gateway TLS interception. If unset, the Cloudflare Root CA handles interception.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/cloudflare/cloudflare/5.30.0/docs/resources/zero_trust_gateway_settings#certificate ZeroTrustGatewaySettings#certificate}
        /// </remarks>
        [JsiiProperty(name: "certificate", typeJson: "{\"fqn\":\"cloudflare.zeroTrustGatewaySettings.ZeroTrustGatewaySettingsSettingsRegionsCertificate\"}", isOptional: true)]
        [Amazon.JSII.Runtime.Deputy.JsiiOptional]
        cloudflare.ZeroTrustGatewaySettings.IZeroTrustGatewaySettingsSettingsRegionsCertificate? Certificate
        {
            get
            {
                return null;
            }
        }

        /// <summary>Specify whether to inspect encrypted HTTP traffic.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/cloudflare/cloudflare/5.30.0/docs/resources/zero_trust_gateway_settings#tls_decrypt ZeroTrustGatewaySettings#tls_decrypt}
        /// </remarks>
        [JsiiProperty(name: "tlsDecrypt", typeJson: "{\"fqn\":\"cloudflare.zeroTrustGatewaySettings.ZeroTrustGatewaySettingsSettingsRegionsTlsDecrypt\"}", isOptional: true)]
        [Amazon.JSII.Runtime.Deputy.JsiiOptional]
        cloudflare.ZeroTrustGatewaySettings.IZeroTrustGatewaySettingsSettingsRegionsTlsDecrypt? TlsDecrypt
        {
            get
            {
                return null;
            }
        }

        [JsiiTypeProxy(nativeType: typeof(IZeroTrustGatewaySettingsSettingsRegions), fullyQualifiedName: "cloudflare.zeroTrustGatewaySettings.ZeroTrustGatewaySettingsSettingsRegions")]
        internal sealed class _Proxy : DeputyBase, cloudflare.ZeroTrustGatewaySettings.IZeroTrustGatewaySettingsSettingsRegions
        {
            private _Proxy(ByRefValue reference): base(reference)
            {
            }

            /// <summary>Specify certificate settings for Gateway TLS interception. If unset, the Cloudflare Root CA handles interception.</summary>
            /// <remarks>
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/cloudflare/cloudflare/5.30.0/docs/resources/zero_trust_gateway_settings#certificate ZeroTrustGatewaySettings#certificate}
            /// </remarks>
            [JsiiOptional]
            [JsiiProperty(name: "certificate", typeJson: "{\"fqn\":\"cloudflare.zeroTrustGatewaySettings.ZeroTrustGatewaySettingsSettingsRegionsCertificate\"}", isOptional: true)]
            public cloudflare.ZeroTrustGatewaySettings.IZeroTrustGatewaySettingsSettingsRegionsCertificate? Certificate
            {
                get => GetInstanceProperty<cloudflare.ZeroTrustGatewaySettings.IZeroTrustGatewaySettingsSettingsRegionsCertificate?>();
            }

            /// <summary>Specify whether to inspect encrypted HTTP traffic.</summary>
            /// <remarks>
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/cloudflare/cloudflare/5.30.0/docs/resources/zero_trust_gateway_settings#tls_decrypt ZeroTrustGatewaySettings#tls_decrypt}
            /// </remarks>
            [JsiiOptional]
            [JsiiProperty(name: "tlsDecrypt", typeJson: "{\"fqn\":\"cloudflare.zeroTrustGatewaySettings.ZeroTrustGatewaySettingsSettingsRegionsTlsDecrypt\"}", isOptional: true)]
            public cloudflare.ZeroTrustGatewaySettings.IZeroTrustGatewaySettingsSettingsRegionsTlsDecrypt? TlsDecrypt
            {
                get => GetInstanceProperty<cloudflare.ZeroTrustGatewaySettings.IZeroTrustGatewaySettingsSettingsRegionsTlsDecrypt?>();
            }
        }
    }
}
