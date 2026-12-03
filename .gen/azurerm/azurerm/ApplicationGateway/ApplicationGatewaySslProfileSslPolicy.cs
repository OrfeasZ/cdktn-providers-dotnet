using Amazon.JSII.Runtime.Deputy;

#pragma warning disable CS0672,CS0809,CS1591

namespace azurerm.ApplicationGateway
{
    [JsiiByValue(fqn: "azurerm.applicationGateway.ApplicationGatewaySslProfileSslPolicy")]
    public class ApplicationGatewaySslProfileSslPolicy : azurerm.ApplicationGateway.IApplicationGatewaySslProfileSslPolicy
    {
        /// <summary>A list of accepted cipher suites.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/application_gateway#cipher_suites ApplicationGateway#cipher_suites}
        /// </remarks>
        [JsiiOptional]
        [JsiiProperty(name: "cipherSuites", typeJson: "{\"collection\":{\"elementtype\":{\"primitive\":\"string\"},\"kind\":\"array\"}}", isOptional: true)]
        public string[]? CipherSuites
        {
            get;
            set;
        }

        /// <summary>A list of SSL Protocols which should be disabled on this Application Gateway.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/application_gateway#disabled_protocols ApplicationGateway#disabled_protocols}
        /// </remarks>
        [JsiiOptional]
        [JsiiProperty(name: "disabledProtocols", typeJson: "{\"collection\":{\"elementtype\":{\"primitive\":\"string\"},\"kind\":\"array\"}}", isOptional: true)]
        public string[]? DisabledProtocols
        {
            get;
            set;
        }

        /// <summary>The minimal TLS version.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/application_gateway#min_protocol_version ApplicationGateway#min_protocol_version}
        /// </remarks>
        [JsiiOptional]
        [JsiiProperty(name: "minProtocolVersion", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
        public string? MinProtocolVersion
        {
            get;
            set;
        }

        /// <summary>The Name of the Policy e.g. AppGwSslPolicy20170401S. Not compatible with `disabled_protocols`.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/application_gateway#policy_name ApplicationGateway#policy_name}
        /// </remarks>
        [JsiiOptional]
        [JsiiProperty(name: "policyName", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
        public string? PolicyName
        {
            get;
            set;
        }

        /// <summary>The Type of the Policy.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/application_gateway#policy_type ApplicationGateway#policy_type}
        /// </remarks>
        [JsiiOptional]
        [JsiiProperty(name: "policyType", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
        public string? PolicyType
        {
            get;
            set;
        }
    }
}
