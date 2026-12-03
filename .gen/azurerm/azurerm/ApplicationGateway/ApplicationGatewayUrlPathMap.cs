using Amazon.JSII.Runtime.Deputy;

#pragma warning disable CS0672,CS0809,CS1591

namespace azurerm.ApplicationGateway
{
    #pragma warning disable CS8618

    [JsiiByValue(fqn: "azurerm.applicationGateway.ApplicationGatewayUrlPathMap")]
    public class ApplicationGatewayUrlPathMap : azurerm.ApplicationGateway.IApplicationGatewayUrlPathMap
    {
        /// <summary>The Name of the URL Path Map.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/application_gateway#name ApplicationGateway#name}
        /// </remarks>
        [JsiiProperty(name: "name", typeJson: "{\"primitive\":\"string\"}")]
        public string Name
        {
            get;
            set;
        }

        private object _pathRule;

        /// <summary>path_rule block.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/application_gateway#path_rule ApplicationGateway#path_rule}
        /// <para>Type union: either <see cref="Io.Cdktn.IResolvable" /> or (<see cref="azurerm.ApplicationGateway.IApplicationGatewayUrlPathMapPathRule" />)[]</para>
        /// </remarks>
        [JsiiProperty(name: "pathRule", typeJson: "{\"union\":{\"types\":[{\"fqn\":\"cdktn.IResolvable\"},{\"collection\":{\"elementtype\":{\"fqn\":\"azurerm.applicationGateway.ApplicationGatewayUrlPathMapPathRule\"},\"kind\":\"array\"}}]}}")]
        public object PathRule
        {
            get => _pathRule;
            set
            {
                if (Amazon.JSII.Runtime.Configuration.RuntimeTypeChecking)
                {
                    switch (value)
                    {
                        case Io.Cdktn.IResolvable cast_cd4240:
                            break;
                        case azurerm.ApplicationGateway.IApplicationGatewayUrlPathMapPathRule[] cast_cd4240:
                            break;
                        case Amazon.JSII.Runtime.Deputy.AnonymousObject cast_cd4240:
                            // Not enough information to type-check...
                            break;
                        case null:
                            throw new System.ArgumentException($"Expected {nameof(value)} to be one of: {typeof(Io.Cdktn.IResolvable).FullName}, {typeof(azurerm.ApplicationGateway.IApplicationGatewayUrlPathMapPathRule).FullName}[]; received null", nameof(value));
                        default:
                            throw new System.ArgumentException($"Expected {nameof(value)} to be one of: {typeof(Io.Cdktn.IResolvable).FullName}, {typeof(azurerm.ApplicationGateway.IApplicationGatewayUrlPathMapPathRule).FullName}[]; received {value.GetType().FullName}", nameof(value));
                    }
                }
                _pathRule = value;
            }
        }

        /// <summary>The Name of the Default Backend Address Pool which should be used for this URL Path Map.</summary>
        /// <remarks>
        /// Cannot be set if <c>default_redirect_configuration_name</c> is set.
        ///
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/application_gateway#default_backend_address_pool_name ApplicationGateway#default_backend_address_pool_name}
        /// </remarks>
        [JsiiOptional]
        [JsiiProperty(name: "defaultBackendAddressPoolName", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
        public string? DefaultBackendAddressPoolName
        {
            get;
            set;
        }

        /// <summary>The Name of the Default Backend HTTP Settings Collection which should be used for this URL Path Map.</summary>
        /// <remarks>
        /// Cannot be set if <c>default_redirect_configuration_name</c> is set.
        ///
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/application_gateway#default_backend_http_settings_name ApplicationGateway#default_backend_http_settings_name}
        /// </remarks>
        [JsiiOptional]
        [JsiiProperty(name: "defaultBackendHttpSettingsName", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
        public string? DefaultBackendHttpSettingsName
        {
            get;
            set;
        }

        /// <summary>The Name of the Default Redirect Configuration which should be used for this URL Path Map.</summary>
        /// <remarks>
        /// Cannot be set if either <c>default_backend_address_pool_name</c> or <c>default_backend_http_settings_name</c> is set.
        ///
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/application_gateway#default_redirect_configuration_name ApplicationGateway#default_redirect_configuration_name}
        /// </remarks>
        [JsiiOptional]
        [JsiiProperty(name: "defaultRedirectConfigurationName", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
        public string? DefaultRedirectConfigurationName
        {
            get;
            set;
        }

        /// <summary>The Name of the Default Rewrite Rule Set which should be used for this URL Path Map.</summary>
        /// <remarks>
        /// Only valid for v2 SKUs.
        ///
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/application_gateway#default_rewrite_rule_set_name ApplicationGateway#default_rewrite_rule_set_name}
        /// </remarks>
        [JsiiOptional]
        [JsiiProperty(name: "defaultRewriteRuleSetName", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
        public string? DefaultRewriteRuleSetName
        {
            get;
            set;
        }
    }
}
