using Amazon.JSII.Runtime.Deputy;

#pragma warning disable CS0672,CS0809,CS1591

namespace azurerm.ApplicationGateway
{
    #pragma warning disable CS8618

    [JsiiByValue(fqn: "azurerm.applicationGateway.ApplicationGatewayWafConfigurationExclusion")]
    public class ApplicationGatewayWafConfigurationExclusion : azurerm.ApplicationGateway.IApplicationGatewayWafConfigurationExclusion
    {
        /// <summary>Match variable of the exclusion rule to exclude header, cookie or GET arguments.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/application_gateway#match_variable ApplicationGateway#match_variable}
        /// </remarks>
        [JsiiProperty(name: "matchVariable", typeJson: "{\"primitive\":\"string\"}")]
        public string MatchVariable
        {
            get;
            set;
        }

        /// <summary>String value which will be used for the filter operation. If empty will exclude all traffic on this `match_variable`.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/application_gateway#selector ApplicationGateway#selector}
        /// </remarks>
        [JsiiOptional]
        [JsiiProperty(name: "selector", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
        public string? Selector
        {
            get;
            set;
        }

        /// <summary>Operator which will be used to search in the variable content.</summary>
        /// <remarks>
        /// If empty will exclude all traffic on this <c>match_variable</c>.
        ///
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/application_gateway#selector_match_operator ApplicationGateway#selector_match_operator}
        /// </remarks>
        [JsiiOptional]
        [JsiiProperty(name: "selectorMatchOperator", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
        public string? SelectorMatchOperator
        {
            get;
            set;
        }
    }
}
