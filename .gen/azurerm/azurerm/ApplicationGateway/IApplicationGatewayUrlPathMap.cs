using Amazon.JSII.Runtime.Deputy;

#pragma warning disable CS0672,CS0809,CS1591

namespace azurerm.ApplicationGateway
{
    [JsiiInterface(nativeType: typeof(IApplicationGatewayUrlPathMap), fullyQualifiedName: "azurerm.applicationGateway.ApplicationGatewayUrlPathMap")]
    public interface IApplicationGatewayUrlPathMap
    {
        /// <summary>The Name of the URL Path Map.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/application_gateway#name ApplicationGateway#name}
        /// </remarks>
        [JsiiProperty(name: "name", typeJson: "{\"primitive\":\"string\"}")]
        string Name
        {
            get;
        }

        /// <summary>path_rule block.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/application_gateway#path_rule ApplicationGateway#path_rule}
        /// <para>Type union: either <see cref="Io.Cdktn.IResolvable" /> or (<see cref="azurerm.ApplicationGateway.IApplicationGatewayUrlPathMapPathRule" />)[]</para>
        /// </remarks>
        [JsiiProperty(name: "pathRule", typeJson: "{\"union\":{\"types\":[{\"fqn\":\"cdktn.IResolvable\"},{\"collection\":{\"elementtype\":{\"fqn\":\"azurerm.applicationGateway.ApplicationGatewayUrlPathMapPathRule\"},\"kind\":\"array\"}}]}}")]
        object PathRule
        {
            get;
        }

        /// <summary>The Name of the Default Backend Address Pool which should be used for this URL Path Map.</summary>
        /// <remarks>
        /// Cannot be set if <c>default_redirect_configuration_name</c> is set.
        ///
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/application_gateway#default_backend_address_pool_name ApplicationGateway#default_backend_address_pool_name}
        /// </remarks>
        [JsiiProperty(name: "defaultBackendAddressPoolName", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
        [Amazon.JSII.Runtime.Deputy.JsiiOptional]
        string? DefaultBackendAddressPoolName
        {
            get
            {
                return null;
            }
        }

        /// <summary>The Name of the Default Backend HTTP Settings Collection which should be used for this URL Path Map.</summary>
        /// <remarks>
        /// Cannot be set if <c>default_redirect_configuration_name</c> is set.
        ///
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/application_gateway#default_backend_http_settings_name ApplicationGateway#default_backend_http_settings_name}
        /// </remarks>
        [JsiiProperty(name: "defaultBackendHttpSettingsName", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
        [Amazon.JSII.Runtime.Deputy.JsiiOptional]
        string? DefaultBackendHttpSettingsName
        {
            get
            {
                return null;
            }
        }

        /// <summary>The Name of the Default Redirect Configuration which should be used for this URL Path Map.</summary>
        /// <remarks>
        /// Cannot be set if either <c>default_backend_address_pool_name</c> or <c>default_backend_http_settings_name</c> is set.
        ///
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/application_gateway#default_redirect_configuration_name ApplicationGateway#default_redirect_configuration_name}
        /// </remarks>
        [JsiiProperty(name: "defaultRedirectConfigurationName", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
        [Amazon.JSII.Runtime.Deputy.JsiiOptional]
        string? DefaultRedirectConfigurationName
        {
            get
            {
                return null;
            }
        }

        /// <summary>The Name of the Default Rewrite Rule Set which should be used for this URL Path Map.</summary>
        /// <remarks>
        /// Only valid for v2 SKUs.
        ///
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/application_gateway#default_rewrite_rule_set_name ApplicationGateway#default_rewrite_rule_set_name}
        /// </remarks>
        [JsiiProperty(name: "defaultRewriteRuleSetName", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
        [Amazon.JSII.Runtime.Deputy.JsiiOptional]
        string? DefaultRewriteRuleSetName
        {
            get
            {
                return null;
            }
        }

        [JsiiTypeProxy(nativeType: typeof(IApplicationGatewayUrlPathMap), fullyQualifiedName: "azurerm.applicationGateway.ApplicationGatewayUrlPathMap")]
        internal sealed class _Proxy : DeputyBase, azurerm.ApplicationGateway.IApplicationGatewayUrlPathMap
        {
            private _Proxy(ByRefValue reference): base(reference)
            {
            }

            /// <summary>The Name of the URL Path Map.</summary>
            /// <remarks>
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/application_gateway#name ApplicationGateway#name}
            /// </remarks>
            [JsiiProperty(name: "name", typeJson: "{\"primitive\":\"string\"}")]
            public string Name
            {
                get => GetInstanceProperty<string>()!;
            }

            /// <summary>path_rule block.</summary>
            /// <remarks>
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/application_gateway#path_rule ApplicationGateway#path_rule}
            /// <para>Type union: either <see cref="Io.Cdktn.IResolvable" /> or (<see cref="azurerm.ApplicationGateway.IApplicationGatewayUrlPathMapPathRule" />)[]</para>
            /// </remarks>
            [JsiiProperty(name: "pathRule", typeJson: "{\"union\":{\"types\":[{\"fqn\":\"cdktn.IResolvable\"},{\"collection\":{\"elementtype\":{\"fqn\":\"azurerm.applicationGateway.ApplicationGatewayUrlPathMapPathRule\"},\"kind\":\"array\"}}]}}")]
            public object PathRule
            {
                get => GetInstanceProperty<object>()!;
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
                get => GetInstanceProperty<string?>();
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
                get => GetInstanceProperty<string?>();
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
                get => GetInstanceProperty<string?>();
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
                get => GetInstanceProperty<string?>();
            }
        }
    }
}
