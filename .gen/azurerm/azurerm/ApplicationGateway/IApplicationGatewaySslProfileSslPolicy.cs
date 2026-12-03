using Amazon.JSII.Runtime.Deputy;

#pragma warning disable CS0672,CS0809,CS1591

namespace azurerm.ApplicationGateway
{
    [JsiiInterface(nativeType: typeof(IApplicationGatewaySslProfileSslPolicy), fullyQualifiedName: "azurerm.applicationGateway.ApplicationGatewaySslProfileSslPolicy")]
    public interface IApplicationGatewaySslProfileSslPolicy
    {
        /// <summary>A list of accepted cipher suites.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/application_gateway#cipher_suites ApplicationGateway#cipher_suites}
        /// </remarks>
        [JsiiProperty(name: "cipherSuites", typeJson: "{\"collection\":{\"elementtype\":{\"primitive\":\"string\"},\"kind\":\"array\"}}", isOptional: true)]
        [Amazon.JSII.Runtime.Deputy.JsiiOptional]
        string[]? CipherSuites
        {
            get
            {
                return null;
            }
        }

        /// <summary>A list of SSL Protocols which should be disabled on this Application Gateway.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/application_gateway#disabled_protocols ApplicationGateway#disabled_protocols}
        /// </remarks>
        [JsiiProperty(name: "disabledProtocols", typeJson: "{\"collection\":{\"elementtype\":{\"primitive\":\"string\"},\"kind\":\"array\"}}", isOptional: true)]
        [Amazon.JSII.Runtime.Deputy.JsiiOptional]
        string[]? DisabledProtocols
        {
            get
            {
                return null;
            }
        }

        /// <summary>The minimal TLS version.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/application_gateway#min_protocol_version ApplicationGateway#min_protocol_version}
        /// </remarks>
        [JsiiProperty(name: "minProtocolVersion", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
        [Amazon.JSII.Runtime.Deputy.JsiiOptional]
        string? MinProtocolVersion
        {
            get
            {
                return null;
            }
        }

        /// <summary>The Name of the Policy e.g. AppGwSslPolicy20170401S. Not compatible with `disabled_protocols`.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/application_gateway#policy_name ApplicationGateway#policy_name}
        /// </remarks>
        [JsiiProperty(name: "policyName", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
        [Amazon.JSII.Runtime.Deputy.JsiiOptional]
        string? PolicyName
        {
            get
            {
                return null;
            }
        }

        /// <summary>The Type of the Policy.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/application_gateway#policy_type ApplicationGateway#policy_type}
        /// </remarks>
        [JsiiProperty(name: "policyType", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
        [Amazon.JSII.Runtime.Deputy.JsiiOptional]
        string? PolicyType
        {
            get
            {
                return null;
            }
        }

        [JsiiTypeProxy(nativeType: typeof(IApplicationGatewaySslProfileSslPolicy), fullyQualifiedName: "azurerm.applicationGateway.ApplicationGatewaySslProfileSslPolicy")]
        internal sealed class _Proxy : DeputyBase, azurerm.ApplicationGateway.IApplicationGatewaySslProfileSslPolicy
        {
            private _Proxy(ByRefValue reference): base(reference)
            {
            }

            /// <summary>A list of accepted cipher suites.</summary>
            /// <remarks>
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/application_gateway#cipher_suites ApplicationGateway#cipher_suites}
            /// </remarks>
            [JsiiOptional]
            [JsiiProperty(name: "cipherSuites", typeJson: "{\"collection\":{\"elementtype\":{\"primitive\":\"string\"},\"kind\":\"array\"}}", isOptional: true)]
            public string[]? CipherSuites
            {
                get => GetInstanceProperty<string[]?>();
            }

            /// <summary>A list of SSL Protocols which should be disabled on this Application Gateway.</summary>
            /// <remarks>
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/application_gateway#disabled_protocols ApplicationGateway#disabled_protocols}
            /// </remarks>
            [JsiiOptional]
            [JsiiProperty(name: "disabledProtocols", typeJson: "{\"collection\":{\"elementtype\":{\"primitive\":\"string\"},\"kind\":\"array\"}}", isOptional: true)]
            public string[]? DisabledProtocols
            {
                get => GetInstanceProperty<string[]?>();
            }

            /// <summary>The minimal TLS version.</summary>
            /// <remarks>
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/application_gateway#min_protocol_version ApplicationGateway#min_protocol_version}
            /// </remarks>
            [JsiiOptional]
            [JsiiProperty(name: "minProtocolVersion", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
            public string? MinProtocolVersion
            {
                get => GetInstanceProperty<string?>();
            }

            /// <summary>The Name of the Policy e.g. AppGwSslPolicy20170401S. Not compatible with `disabled_protocols`.</summary>
            /// <remarks>
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/application_gateway#policy_name ApplicationGateway#policy_name}
            /// </remarks>
            [JsiiOptional]
            [JsiiProperty(name: "policyName", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
            public string? PolicyName
            {
                get => GetInstanceProperty<string?>();
            }

            /// <summary>The Type of the Policy.</summary>
            /// <remarks>
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/application_gateway#policy_type ApplicationGateway#policy_type}
            /// </remarks>
            [JsiiOptional]
            [JsiiProperty(name: "policyType", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
            public string? PolicyType
            {
                get => GetInstanceProperty<string?>();
            }
        }
    }
}
