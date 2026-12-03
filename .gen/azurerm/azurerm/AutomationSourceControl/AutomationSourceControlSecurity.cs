using Amazon.JSII.Runtime.Deputy;

#pragma warning disable CS0672,CS0809,CS1591

namespace azurerm.AutomationSourceControl
{
    #pragma warning disable CS8618

    [JsiiByValue(fqn: "azurerm.automationSourceControl.AutomationSourceControlSecurity")]
    public class AutomationSourceControlSecurity : azurerm.AutomationSourceControl.IAutomationSourceControlSecurity
    {
        /// <summary>The access token of specified repo.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/automation_source_control#token AutomationSourceControl#token}
        /// </remarks>
        [JsiiProperty(name: "token", typeJson: "{\"primitive\":\"string\"}")]
        public string Token
        {
            get;
            set;
        }

        /// <summary>The token type.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/automation_source_control#token_type AutomationSourceControl#token_type}
        /// </remarks>
        [JsiiProperty(name: "tokenType", typeJson: "{\"primitive\":\"string\"}")]
        public string TokenType
        {
            get;
            set;
        }

        /// <summary>The refresh token of specified repository.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/automation_source_control#refresh_token AutomationSourceControl#refresh_token}
        /// </remarks>
        [JsiiOptional]
        [JsiiProperty(name: "refreshToken", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
        public string? RefreshToken
        {
            get;
            set;
        }
    }
}
