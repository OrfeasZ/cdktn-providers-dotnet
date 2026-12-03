using Amazon.JSII.Runtime.Deputy;

#pragma warning disable CS0672,CS0809,CS1591

namespace azurerm.ApplicationGateway
{
    [JsiiInterface(nativeType: typeof(IApplicationGatewayUrlPathMapPathRule), fullyQualifiedName: "azurerm.applicationGateway.ApplicationGatewayUrlPathMapPathRule")]
    public interface IApplicationGatewayUrlPathMapPathRule
    {
        /// <summary>The Name of the Path Rule.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/application_gateway#name ApplicationGateway#name}
        /// </remarks>
        [JsiiProperty(name: "name", typeJson: "{\"primitive\":\"string\"}")]
        string Name
        {
            get;
        }

        /// <summary>A list of Paths used in this Path Rule.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/application_gateway#paths ApplicationGateway#paths}
        /// </remarks>
        [JsiiProperty(name: "paths", typeJson: "{\"collection\":{\"elementtype\":{\"primitive\":\"string\"},\"kind\":\"array\"}}")]
        string[] Paths
        {
            get;
        }

        /// <summary>The Name of the Backend Address Pool to use for this Path Rule.</summary>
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

        /// <summary>The Name of the Backend HTTP Settings Collection to use for this Path Rule.</summary>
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

        /// <summary>The ID of the Web Application Firewall Policy which should be used as an HTTP Listener.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/application_gateway#firewall_policy_id ApplicationGateway#firewall_policy_id}
        /// </remarks>
        [JsiiProperty(name: "firewallPolicyId", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
        [Amazon.JSII.Runtime.Deputy.JsiiOptional]
        string? FirewallPolicyId
        {
            get
            {
                return null;
            }
        }

        /// <summary>The Name of a Redirect Configuration to use for this Path Rule.</summary>
        /// <remarks>
        /// Cannot be set if <c>backend_address_pool_name</c> or <c>backend_http_settings_name</c> is set.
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

        /// <summary>The Name of the Rewrite Rule Set which should be used for this URL Path Map.</summary>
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

        [JsiiTypeProxy(nativeType: typeof(IApplicationGatewayUrlPathMapPathRule), fullyQualifiedName: "azurerm.applicationGateway.ApplicationGatewayUrlPathMapPathRule")]
        internal sealed class _Proxy : DeputyBase, azurerm.ApplicationGateway.IApplicationGatewayUrlPathMapPathRule
        {
            private _Proxy(ByRefValue reference): base(reference)
            {
            }

            /// <summary>The Name of the Path Rule.</summary>
            /// <remarks>
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/application_gateway#name ApplicationGateway#name}
            /// </remarks>
            [JsiiProperty(name: "name", typeJson: "{\"primitive\":\"string\"}")]
            public string Name
            {
                get => GetInstanceProperty<string>()!;
            }

            /// <summary>A list of Paths used in this Path Rule.</summary>
            /// <remarks>
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/application_gateway#paths ApplicationGateway#paths}
            /// </remarks>
            [JsiiProperty(name: "paths", typeJson: "{\"collection\":{\"elementtype\":{\"primitive\":\"string\"},\"kind\":\"array\"}}")]
            public string[] Paths
            {
                get => GetInstanceProperty<string[]>()!;
            }

            /// <summary>The Name of the Backend Address Pool to use for this Path Rule.</summary>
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

            /// <summary>The Name of the Backend HTTP Settings Collection to use for this Path Rule.</summary>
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

            /// <summary>The ID of the Web Application Firewall Policy which should be used as an HTTP Listener.</summary>
            /// <remarks>
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/application_gateway#firewall_policy_id ApplicationGateway#firewall_policy_id}
            /// </remarks>
            [JsiiOptional]
            [JsiiProperty(name: "firewallPolicyId", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
            public string? FirewallPolicyId
            {
                get => GetInstanceProperty<string?>();
            }

            /// <summary>The Name of a Redirect Configuration to use for this Path Rule.</summary>
            /// <remarks>
            /// Cannot be set if <c>backend_address_pool_name</c> or <c>backend_http_settings_name</c> is set.
            ///
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/application_gateway#redirect_configuration_name ApplicationGateway#redirect_configuration_name}
            /// </remarks>
            [JsiiOptional]
            [JsiiProperty(name: "redirectConfigurationName", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
            public string? RedirectConfigurationName
            {
                get => GetInstanceProperty<string?>();
            }

            /// <summary>The Name of the Rewrite Rule Set which should be used for this URL Path Map.</summary>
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
        }
    }
}
