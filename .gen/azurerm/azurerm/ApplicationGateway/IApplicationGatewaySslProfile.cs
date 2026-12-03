using Amazon.JSII.Runtime.Deputy;

#pragma warning disable CS0672,CS0809,CS1591

namespace azurerm.ApplicationGateway
{
    [JsiiInterface(nativeType: typeof(IApplicationGatewaySslProfile), fullyQualifiedName: "azurerm.applicationGateway.ApplicationGatewaySslProfile")]
    public interface IApplicationGatewaySslProfile
    {
        /// <summary>The name of the SSL Profile that is unique within this Application Gateway.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/application_gateway#name ApplicationGateway#name}
        /// </remarks>
        [JsiiProperty(name: "name", typeJson: "{\"primitive\":\"string\"}")]
        string Name
        {
            get;
        }

        /// <summary>The client authentication mode.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/application_gateway#client_authentication_mode ApplicationGateway#client_authentication_mode}
        /// </remarks>
        [JsiiProperty(name: "clientAuthenticationMode", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
        [Amazon.JSII.Runtime.Deputy.JsiiOptional]
        string? ClientAuthenticationMode
        {
            get
            {
                return null;
            }
        }

        /// <summary>ssl_policy block.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/application_gateway#ssl_policy ApplicationGateway#ssl_policy}
        /// </remarks>
        [JsiiProperty(name: "sslPolicy", typeJson: "{\"fqn\":\"azurerm.applicationGateway.ApplicationGatewaySslProfileSslPolicy\"}", isOptional: true)]
        [Amazon.JSII.Runtime.Deputy.JsiiOptional]
        azurerm.ApplicationGateway.IApplicationGatewaySslProfileSslPolicy? SslPolicy
        {
            get
            {
                return null;
            }
        }

        /// <summary>The names of the Trusted Client Certificates that will be used to authenticate requests from clients.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/application_gateway#trusted_client_certificate_names ApplicationGateway#trusted_client_certificate_names}
        /// </remarks>
        [JsiiProperty(name: "trustedClientCertificateNames", typeJson: "{\"collection\":{\"elementtype\":{\"primitive\":\"string\"},\"kind\":\"array\"}}", isOptional: true)]
        [Amazon.JSII.Runtime.Deputy.JsiiOptional]
        string[]? TrustedClientCertificateNames
        {
            get
            {
                return null;
            }
        }

        /// <summary>Whether client certificate issuer DN should be verified.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/application_gateway#verify_client_certificate_issuer_dn ApplicationGateway#verify_client_certificate_issuer_dn}
        /// <para>Type union: either bool or <see cref="Io.Cdktn.IResolvable" /></para>
        /// </remarks>
        [JsiiProperty(name: "verifyClientCertificateIssuerDn", typeJson: "{\"union\":{\"types\":[{\"primitive\":\"boolean\"},{\"fqn\":\"cdktn.IResolvable\"}]}}", isOptional: true)]
        [Amazon.JSII.Runtime.Deputy.JsiiOptional]
        object? VerifyClientCertificateIssuerDn
        {
            get
            {
                return null;
            }
        }

        /// <summary>The method to check client certificate revocation status.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/application_gateway#verify_client_certificate_revocation ApplicationGateway#verify_client_certificate_revocation}
        /// </remarks>
        [JsiiProperty(name: "verifyClientCertificateRevocation", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
        [Amazon.JSII.Runtime.Deputy.JsiiOptional]
        string? VerifyClientCertificateRevocation
        {
            get
            {
                return null;
            }
        }

        [JsiiTypeProxy(nativeType: typeof(IApplicationGatewaySslProfile), fullyQualifiedName: "azurerm.applicationGateway.ApplicationGatewaySslProfile")]
        internal sealed class _Proxy : DeputyBase, azurerm.ApplicationGateway.IApplicationGatewaySslProfile
        {
            private _Proxy(ByRefValue reference): base(reference)
            {
            }

            /// <summary>The name of the SSL Profile that is unique within this Application Gateway.</summary>
            /// <remarks>
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/application_gateway#name ApplicationGateway#name}
            /// </remarks>
            [JsiiProperty(name: "name", typeJson: "{\"primitive\":\"string\"}")]
            public string Name
            {
                get => GetInstanceProperty<string>()!;
            }

            /// <summary>The client authentication mode.</summary>
            /// <remarks>
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/application_gateway#client_authentication_mode ApplicationGateway#client_authentication_mode}
            /// </remarks>
            [JsiiOptional]
            [JsiiProperty(name: "clientAuthenticationMode", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
            public string? ClientAuthenticationMode
            {
                get => GetInstanceProperty<string?>();
            }

            /// <summary>ssl_policy block.</summary>
            /// <remarks>
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/application_gateway#ssl_policy ApplicationGateway#ssl_policy}
            /// </remarks>
            [JsiiOptional]
            [JsiiProperty(name: "sslPolicy", typeJson: "{\"fqn\":\"azurerm.applicationGateway.ApplicationGatewaySslProfileSslPolicy\"}", isOptional: true)]
            public azurerm.ApplicationGateway.IApplicationGatewaySslProfileSslPolicy? SslPolicy
            {
                get => GetInstanceProperty<azurerm.ApplicationGateway.IApplicationGatewaySslProfileSslPolicy?>();
            }

            /// <summary>The names of the Trusted Client Certificates that will be used to authenticate requests from clients.</summary>
            /// <remarks>
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/application_gateway#trusted_client_certificate_names ApplicationGateway#trusted_client_certificate_names}
            /// </remarks>
            [JsiiOptional]
            [JsiiProperty(name: "trustedClientCertificateNames", typeJson: "{\"collection\":{\"elementtype\":{\"primitive\":\"string\"},\"kind\":\"array\"}}", isOptional: true)]
            public string[]? TrustedClientCertificateNames
            {
                get => GetInstanceProperty<string[]?>();
            }

            /// <summary>Whether client certificate issuer DN should be verified.</summary>
            /// <remarks>
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/application_gateway#verify_client_certificate_issuer_dn ApplicationGateway#verify_client_certificate_issuer_dn}
            /// <para>Type union: either bool or <see cref="Io.Cdktn.IResolvable" /></para>
            /// </remarks>
            [JsiiOptional]
            [JsiiProperty(name: "verifyClientCertificateIssuerDn", typeJson: "{\"union\":{\"types\":[{\"primitive\":\"boolean\"},{\"fqn\":\"cdktn.IResolvable\"}]}}", isOptional: true)]
            public object? VerifyClientCertificateIssuerDn
            {
                get => GetInstanceProperty<object?>();
            }

            /// <summary>The method to check client certificate revocation status.</summary>
            /// <remarks>
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/application_gateway#verify_client_certificate_revocation ApplicationGateway#verify_client_certificate_revocation}
            /// </remarks>
            [JsiiOptional]
            [JsiiProperty(name: "verifyClientCertificateRevocation", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
            public string? VerifyClientCertificateRevocation
            {
                get => GetInstanceProperty<string?>();
            }
        }
    }
}
