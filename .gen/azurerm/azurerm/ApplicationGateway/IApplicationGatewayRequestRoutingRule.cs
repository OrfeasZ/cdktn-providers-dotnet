using Amazon.JSII.Runtime.Deputy;

#pragma warning disable CS0672,CS0809,CS1591

namespace azurerm.ApplicationGateway
{
    [JsiiInterface(nativeType: typeof(IApplicationGatewayRequestRoutingRule), fullyQualifiedName: "azurerm.applicationGateway.ApplicationGatewayRequestRoutingRule")]
    public interface IApplicationGatewayRequestRoutingRule
    {
        /// <summary>The Name of the HTTP Listener which should be used for this Routing Rule.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/application_gateway#http_listener_name ApplicationGateway#http_listener_name}
        /// </remarks>
        [JsiiProperty(name: "httpListenerName", typeJson: "{\"primitive\":\"string\"}")]
        string HttpListenerName
        {
            get;
        }

        /// <summary>The Name of this Request Routing Rule.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/application_gateway#name ApplicationGateway#name}
        /// </remarks>
        [JsiiProperty(name: "name", typeJson: "{\"primitive\":\"string\"}")]
        string Name
        {
            get;
        }

        /// <summary>The Type of Routing that should be used for this Rule.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/application_gateway#rule_type ApplicationGateway#rule_type}
        /// </remarks>
        [JsiiProperty(name: "ruleType", typeJson: "{\"primitive\":\"string\"}")]
        string RuleType
        {
            get;
        }

        /// <summary>The Name of the Backend Address Pool which should be used for this Routing Rule.</summary>
        /// <remarks>
        /// Cannot be set if <c>redirect_configuration_name</c> is set.
        ///
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/application_gateway#backend_address_pool_name ApplicationGateway#backend_address_pool_name}
        /// </remarks>
        [JsiiProperty(name: "backendAddressPoolName", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
        [Amazon.JSII.Runtime.Deputy.JsiiOptional]
        string? BackendAddressPoolName
        {
            get
            {
                return null;
            }
        }

        /// <summary>The Name of the Backend HTTP Settings Collection which should be used for this Routing Rule.</summary>
        /// <remarks>
        /// Cannot be set if <c>redirect_configuration_name</c> is set.
        ///
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/application_gateway#backend_http_settings_name ApplicationGateway#backend_http_settings_name}
        /// </remarks>
        [JsiiProperty(name: "backendHttpSettingsName", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
        [Amazon.JSII.Runtime.Deputy.JsiiOptional]
        string? BackendHttpSettingsName
        {
            get
            {
                return null;
            }
        }

        /// <summary>Rule evaluation order can be dictated by specifying an integer value from `1` to `20000` with `1` being the highest priority and `20000` being the lowest priority.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/application_gateway#priority ApplicationGateway#priority}
        /// </remarks>
        [JsiiProperty(name: "priority", typeJson: "{\"primitive\":\"number\"}", isOptional: true)]
        [Amazon.JSII.Runtime.Deputy.JsiiOptional]
        double? Priority
        {
            get
            {
                return null;
            }
        }

        /// <summary>The Name of the Redirect Configuration which should be used for this Routing Rule.</summary>
        /// <remarks>
        /// Cannot be set if either <c>backend_address_pool_name</c> or <c>backend_http_settings_name</c> is set.
        ///
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/application_gateway#redirect_configuration_name ApplicationGateway#redirect_configuration_name}
        /// </remarks>
        [JsiiProperty(name: "redirectConfigurationName", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
        [Amazon.JSII.Runtime.Deputy.JsiiOptional]
        string? RedirectConfigurationName
        {
            get
            {
                return null;
            }
        }

        /// <summary>The Name of the Rewrite Rule Set which should be used for this Routing Rule.</summary>
        /// <remarks>
        /// Only valid for v2 SKUs.
        ///
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/application_gateway#rewrite_rule_set_name ApplicationGateway#rewrite_rule_set_name}
        /// </remarks>
        [JsiiProperty(name: "rewriteRuleSetName", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
        [Amazon.JSII.Runtime.Deputy.JsiiOptional]
        string? RewriteRuleSetName
        {
            get
            {
                return null;
            }
        }

        /// <summary>The Name of the URL Path Map which should be associated with this Routing Rule.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/application_gateway#url_path_map_name ApplicationGateway#url_path_map_name}
        /// </remarks>
        [JsiiProperty(name: "urlPathMapName", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
        [Amazon.JSII.Runtime.Deputy.JsiiOptional]
        string? UrlPathMapName
        {
            get
            {
                return null;
            }
        }

        [JsiiTypeProxy(nativeType: typeof(IApplicationGatewayRequestRoutingRule), fullyQualifiedName: "azurerm.applicationGateway.ApplicationGatewayRequestRoutingRule")]
        internal sealed class _Proxy : DeputyBase, azurerm.ApplicationGateway.IApplicationGatewayRequestRoutingRule
        {
            private _Proxy(ByRefValue reference): base(reference)
            {
            }

            /// <summary>The Name of the HTTP Listener which should be used for this Routing Rule.</summary>
            /// <remarks>
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/application_gateway#http_listener_name ApplicationGateway#http_listener_name}
            /// </remarks>
            [JsiiProperty(name: "httpListenerName", typeJson: "{\"primitive\":\"string\"}")]
            public string HttpListenerName
            {
                get => GetInstanceProperty<string>()!;
            }

            /// <summary>The Name of this Request Routing Rule.</summary>
            /// <remarks>
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/application_gateway#name ApplicationGateway#name}
            /// </remarks>
            [JsiiProperty(name: "name", typeJson: "{\"primitive\":\"string\"}")]
            public string Name
            {
                get => GetInstanceProperty<string>()!;
            }

            /// <summary>The Type of Routing that should be used for this Rule.</summary>
            /// <remarks>
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/application_gateway#rule_type ApplicationGateway#rule_type}
            /// </remarks>
            [JsiiProperty(name: "ruleType", typeJson: "{\"primitive\":\"string\"}")]
            public string RuleType
            {
                get => GetInstanceProperty<string>()!;
            }

            /// <summary>The Name of the Backend Address Pool which should be used for this Routing Rule.</summary>
            /// <remarks>
            /// Cannot be set if <c>redirect_configuration_name</c> is set.
            ///
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/application_gateway#backend_address_pool_name ApplicationGateway#backend_address_pool_name}
            /// </remarks>
            [JsiiOptional]
            [JsiiProperty(name: "backendAddressPoolName", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
            public string? BackendAddressPoolName
            {
                get => GetInstanceProperty<string?>();
            }

            /// <summary>The Name of the Backend HTTP Settings Collection which should be used for this Routing Rule.</summary>
            /// <remarks>
            /// Cannot be set if <c>redirect_configuration_name</c> is set.
            ///
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/application_gateway#backend_http_settings_name ApplicationGateway#backend_http_settings_name}
            /// </remarks>
            [JsiiOptional]
            [JsiiProperty(name: "backendHttpSettingsName", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
            public string? BackendHttpSettingsName
            {
                get => GetInstanceProperty<string?>();
            }

            /// <summary>Rule evaluation order can be dictated by specifying an integer value from `1` to `20000` with `1` being the highest priority and `20000` being the lowest priority.</summary>
            /// <remarks>
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/application_gateway#priority ApplicationGateway#priority}
            /// </remarks>
            [JsiiOptional]
            [JsiiProperty(name: "priority", typeJson: "{\"primitive\":\"number\"}", isOptional: true)]
            public double? Priority
            {
                get => GetInstanceProperty<double?>();
            }

            /// <summary>The Name of the Redirect Configuration which should be used for this Routing Rule.</summary>
            /// <remarks>
            /// Cannot be set if either <c>backend_address_pool_name</c> or <c>backend_http_settings_name</c> is set.
            ///
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/application_gateway#redirect_configuration_name ApplicationGateway#redirect_configuration_name}
            /// </remarks>
            [JsiiOptional]
            [JsiiProperty(name: "redirectConfigurationName", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
            public string? RedirectConfigurationName
            {
                get => GetInstanceProperty<string?>();
            }

            /// <summary>The Name of the Rewrite Rule Set which should be used for this Routing Rule.</summary>
            /// <remarks>
            /// Only valid for v2 SKUs.
            ///
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/application_gateway#rewrite_rule_set_name ApplicationGateway#rewrite_rule_set_name}
            /// </remarks>
            [JsiiOptional]
            [JsiiProperty(name: "rewriteRuleSetName", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
            public string? RewriteRuleSetName
            {
                get => GetInstanceProperty<string?>();
            }

            /// <summary>The Name of the URL Path Map which should be associated with this Routing Rule.</summary>
            /// <remarks>
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/application_gateway#url_path_map_name ApplicationGateway#url_path_map_name}
            /// </remarks>
            [JsiiOptional]
            [JsiiProperty(name: "urlPathMapName", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
            public string? UrlPathMapName
            {
                get => GetInstanceProperty<string?>();
            }
        }
    }
}
