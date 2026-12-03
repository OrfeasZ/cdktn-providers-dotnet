using Amazon.JSII.Runtime.Deputy;

#pragma warning disable CS0672,CS0809,CS1591

namespace azurerm.FrontdoorRulesEngine
{
    [JsiiByValue(fqn: "azurerm.frontdoorRulesEngine.FrontdoorRulesEngineRuleActionResponseHeader")]
    public class FrontdoorRulesEngineRuleActionResponseHeader : azurerm.FrontdoorRulesEngine.IFrontdoorRulesEngineRuleActionResponseHeader
    {
        /// <summary>The action to take on the header.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/frontdoor_rules_engine#header_action_type FrontdoorRulesEngine#header_action_type}
        /// </remarks>
        [JsiiOptional]
        [JsiiProperty(name: "headerActionType", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
        public string? HeaderActionType
        {
            get;
            set;
        }

        /// <summary>The header name.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/frontdoor_rules_engine#header_name FrontdoorRulesEngine#header_name}
        /// </remarks>
        [JsiiOptional]
        [JsiiProperty(name: "headerName", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
        public string? HeaderName
        {
            get;
            set;
        }

        /// <summary>The header value.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/frontdoor_rules_engine#value FrontdoorRulesEngine#value}
        /// </remarks>
        [JsiiOptional]
        [JsiiProperty(name: "value", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
        public string? Value
        {
            get;
            set;
        }
    }
}
