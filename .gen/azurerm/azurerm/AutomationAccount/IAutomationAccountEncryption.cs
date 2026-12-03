using Amazon.JSII.Runtime.Deputy;

#pragma warning disable CS0672,CS0809,CS1591

namespace azurerm.AutomationAccount
{
    [JsiiInterface(nativeType: typeof(IAutomationAccountEncryption), fullyQualifiedName: "azurerm.automationAccount.AutomationAccountEncryption")]
    public interface IAutomationAccountEncryption
    {
        /// <summary>The ID of the Key Vault Key which should be used to Encrypt the data in this Automation Account.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/automation_account#key_vault_key_id AutomationAccount#key_vault_key_id}
        /// </remarks>
        [JsiiProperty(name: "keyVaultKeyId", typeJson: "{\"primitive\":\"string\"}")]
        string KeyVaultKeyId
        {
            get;
        }

        /// <summary>The User Assigned Managed Identity ID to be used for accessing the Customer Managed Key for encryption.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/automation_account#user_assigned_identity_id AutomationAccount#user_assigned_identity_id}
        /// </remarks>
        [JsiiProperty(name: "userAssignedIdentityId", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
        [Amazon.JSII.Runtime.Deputy.JsiiOptional]
        string? UserAssignedIdentityId
        {
            get
            {
                return null;
            }
        }

        [JsiiTypeProxy(nativeType: typeof(IAutomationAccountEncryption), fullyQualifiedName: "azurerm.automationAccount.AutomationAccountEncryption")]
        internal sealed class _Proxy : DeputyBase, azurerm.AutomationAccount.IAutomationAccountEncryption
        {
            private _Proxy(ByRefValue reference): base(reference)
            {
            }

            /// <summary>The ID of the Key Vault Key which should be used to Encrypt the data in this Automation Account.</summary>
            /// <remarks>
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/automation_account#key_vault_key_id AutomationAccount#key_vault_key_id}
            /// </remarks>
            [JsiiProperty(name: "keyVaultKeyId", typeJson: "{\"primitive\":\"string\"}")]
            public string KeyVaultKeyId
            {
                get => GetInstanceProperty<string>()!;
            }

            /// <summary>The User Assigned Managed Identity ID to be used for accessing the Customer Managed Key for encryption.</summary>
            /// <remarks>
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/automation_account#user_assigned_identity_id AutomationAccount#user_assigned_identity_id}
            /// </remarks>
            [JsiiOptional]
            [JsiiProperty(name: "userAssignedIdentityId", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
            public string? UserAssignedIdentityId
            {
                get => GetInstanceProperty<string?>();
            }
        }
    }
}
