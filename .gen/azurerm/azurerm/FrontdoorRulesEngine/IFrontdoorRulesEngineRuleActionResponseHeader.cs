using Amazon.JSII.Runtime.Deputy;

#pragma warning disable CS0672,CS0809,CS1591

namespace azurerm.FrontdoorRulesEngine
{
    [JsiiInterface(nativeType: typeof(IFrontdoorRulesEngineRuleActionResponseHeader), fullyQualifiedName: "azurerm.frontdoorRulesEngine.FrontdoorRulesEngineRuleActionResponseHeader")]
    public interface IFrontdoorRulesEngineRuleActionResponseHeader
    {
        /// <summary>The action to take on the header.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/frontdoor_rules_engine#header_action_type FrontdoorRulesEngine#header_action_type}
        /// </remarks>
        [JsiiProperty(name: "headerActionType", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
        [Amazon.JSII.Runtime.Deputy.JsiiOptional]
        string? HeaderActionType
        {
            get
            {
                return null;
            }
        }

        /// <summary>The header name.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/frontdoor_rules_engine#header_name FrontdoorRulesEngine#header_name}
        /// </remarks>
        [JsiiProperty(name: "headerName", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
        [Amazon.JSII.Runtime.Deputy.JsiiOptional]
        string? HeaderName
        {
            get
            {
                return null;
            }
        }

        /// <summary>The header value.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/frontdoor_rules_engine#value FrontdoorRulesEngine#value}
        /// </remarks>
        [JsiiProperty(name: "value", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
        [Amazon.JSII.Runtime.Deputy.JsiiOptional]
        string? Value
        {
            get
            {
                return null;
            }
        }

        [JsiiTypeProxy(nativeType: typeof(IFrontdoorRulesEngineRuleActionResponseHeader), fullyQualifiedName: "azurerm.frontdoorRulesEngine.FrontdoorRulesEngineRuleActionResponseHeader")]
        internal sealed class _Proxy : DeputyBase, azurerm.FrontdoorRulesEngine.IFrontdoorRulesEngineRuleActionResponseHeader
        {
            private _Proxy(ByRefValue reference): base(reference)
            {
            }

            /// <summary>The action to take on the header.</summary>
            /// <remarks>
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/frontdoor_rules_engine#header_action_type FrontdoorRulesEngine#header_action_type}
            /// </remarks>
            [JsiiOptional]
            [JsiiProperty(name: "headerActionType", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
            public string? HeaderActionType
            {
                get => GetInstanceProperty<string?>();
            }

            /// <summary>The header name.</summary>
            /// <remarks>
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/frontdoor_rules_engine#header_name FrontdoorRulesEngine#header_name}
            /// </remarks>
            [JsiiOptional]
            [JsiiProperty(name: "headerName", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
            public string? HeaderName
            {
                get => GetInstanceProperty<string?>();
            }

            /// <summary>The header value.</summary>
            /// <remarks>
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/frontdoor_rules_engine#value FrontdoorRulesEngine#value}
            /// </remarks>
            [JsiiOptional]
            [JsiiProperty(name: "value", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
            public string? Value
            {
                get => GetInstanceProperty<string?>();
            }
        }
    }
}
