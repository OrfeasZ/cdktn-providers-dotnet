using Amazon.JSII.Runtime.Deputy;

#pragma warning disable CS0672,CS0809,CS1591

namespace azurerm.ApplicationGateway
{
    #pragma warning disable CS8618

    [JsiiByValue(fqn: "azurerm.applicationGateway.ApplicationGatewayListener")]
    public class ApplicationGatewayListener : azurerm.ApplicationGateway.IApplicationGatewayListener
    {
        /// <summary>The Name of the Frontend IP Configuration used for this Listener.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/application_gateway#frontend_ip_configuration_name ApplicationGateway#frontend_ip_configuration_name}
        /// </remarks>
        [JsiiProperty(name: "frontendIpConfigurationName", typeJson: "{\"primitive\":\"string\"}")]
        public string FrontendIpConfigurationName
        {
            get;
            set;
        }

        /// <summary>The name of the Frontend Port used for this Listener.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/application_gateway#frontend_port_name ApplicationGateway#frontend_port_name}
        /// </remarks>
        [JsiiProperty(name: "frontendPortName", typeJson: "{\"primitive\":\"string\"}")]
        public string FrontendPortName
        {
            get;
            set;
        }

        /// <summary>The Name of the Listener.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/application_gateway#name ApplicationGateway#name}
        /// </remarks>
        [JsiiProperty(name: "name", typeJson: "{\"primitive\":\"string\"}")]
        public string Name
        {
            get;
            set;
        }

        /// <summary>The Protocol to use for this Listener.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/application_gateway#protocol ApplicationGateway#protocol}
        /// </remarks>
        [JsiiProperty(name: "protocol", typeJson: "{\"primitive\":\"string\"}")]
        public string Protocol
        {
            get;
            set;
        }

        /// <summary>A list of Hostnames which should be used for this Listener. It allows special wildcard characters.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/application_gateway#host_names ApplicationGateway#host_names}
        /// </remarks>
        [JsiiOptional]
        [JsiiProperty(name: "hostNames", typeJson: "{\"collection\":{\"elementtype\":{\"primitive\":\"string\"},\"kind\":\"array\"}}", isOptional: true)]
        public string[]? HostNames
        {
            get;
            set;
        }

        /// <summary>The name of the associated SSL Certificate which should be used for this Listener.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/application_gateway#ssl_certificate_name ApplicationGateway#ssl_certificate_name}
        /// </remarks>
        [JsiiOptional]
        [JsiiProperty(name: "sslCertificateName", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
        public string? SslCertificateName
        {
            get;
            set;
        }

        /// <summary>The name of the associated SSL Profile which should be used for this Listener.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/application_gateway#ssl_profile_name ApplicationGateway#ssl_profile_name}
        /// </remarks>
        [JsiiOptional]
        [JsiiProperty(name: "sslProfileName", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
        public string? SslProfileName
        {
            get;
            set;
        }
    }
}
