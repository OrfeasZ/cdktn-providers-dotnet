using Amazon.JSII.Runtime.Deputy;

#pragma warning disable CS0672,CS0809,CS1591

namespace azurerm.SecurityCenterAutomation
{
    #pragma warning disable CS8618

    [JsiiByValue(fqn: "azurerm.securityCenterAutomation.SecurityCenterAutomationSourceRuleSetRule")]
    public class SecurityCenterAutomationSourceRuleSetRule : azurerm.SecurityCenterAutomation.ISecurityCenterAutomationSourceRuleSetRule
    {
        /// <summary>A value that will be compared with the value in `property_path`.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/security_center_automation#expected_value SecurityCenterAutomation#expected_value}
        /// </remarks>
        [JsiiProperty(name: "expectedValue", typeJson: "{\"primitive\":\"string\"}")]
        public string ExpectedValue
        {
            get;
            set;
        }

        /// <summary>The comparison operator to use, must be one of: `Contains`, `EndsWith`, `Equals`, `GreaterThan`, `GreaterThanOrEqualTo`, `LesserThan`, `LesserThanOrEqualTo`, `NotEquals`, `StartsWith`.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/security_center_automation#operator SecurityCenterAutomation#operator}
        /// </remarks>
        [JsiiProperty(name: "operator", typeJson: "{\"primitive\":\"string\"}")]
        public string Operator
        {
            get;
            set;
        }

        /// <summary>The JPath of the entity model property that should be checked.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/security_center_automation#property_path SecurityCenterAutomation#property_path}
        /// </remarks>
        [JsiiProperty(name: "propertyPath", typeJson: "{\"primitive\":\"string\"}")]
        public string PropertyPath
        {
            get;
            set;
        }

        /// <summary>The data type of the compared operands, must be one of: `Integer`, `String`, `Boolean` or `Number`.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/security_center_automation#property_type SecurityCenterAutomation#property_type}
        /// </remarks>
        [JsiiProperty(name: "propertyType", typeJson: "{\"primitive\":\"string\"}")]
        public string PropertyType
        {
            get;
            set;
        }
    }
}
