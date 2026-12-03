using Amazon.JSII.Runtime.Deputy;

#pragma warning disable CS0672,CS0809,CS1591

namespace azurerm.AutomationAccount
{
    #pragma warning disable CS8618

    [JsiiByValue(fqn: "azurerm.automationAccount.AutomationAccountEncryption")]
    public class AutomationAccountEncryption : azurerm.AutomationAccount.IAutomationAccountEncryption
    {
        /// <summary>The ID of the Key Vault Key which should be used to Encrypt the data in this Automation Account.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/automation_account#key_vault_key_id AutomationAccount#key_vault_key_id}
        /// </remarks>
        [JsiiProperty(name: "keyVaultKeyId", typeJson: "{\"primitive\":\"string\"}")]
        public string KeyVaultKeyId
        {
            get;
            set;
        }

        /// <summary>The User Assigned Managed Identity ID to be used for accessing the Customer Managed Key for encryption.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/automation_account#user_assigned_identity_id AutomationAccount#user_assigned_identity_id}
        /// </remarks>
        [JsiiOptional]
        [JsiiProperty(name: "userAssignedIdentityId", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
        public string? UserAssignedIdentityId
        {
            get;
            set;
        }
    }
}
