using Amazon.JSII.Runtime.Deputy;

#pragma warning disable CS0672,CS0809,CS1591

namespace azurerm.SynapseWorkspace
{
    #pragma warning disable CS8618

    [JsiiByValue(fqn: "azurerm.synapseWorkspace.SynapseWorkspaceCustomerManagedKey")]
    public class SynapseWorkspaceCustomerManagedKey : azurerm.SynapseWorkspace.ISynapseWorkspaceCustomerManagedKey
    {
        /// <summary>The Azure Key Vault Key Versionless ID to be used as the Customer Managed Key (CMK) for double encryption (e.g. `https://example-keyvault.vault.azure.net/type/cmk/`).</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/synapse_workspace#key_versionless_id SynapseWorkspace#key_versionless_id}
        /// </remarks>
        [JsiiProperty(name: "keyVersionlessId", typeJson: "{\"primitive\":\"string\"}")]
        public string KeyVersionlessId
        {
            get;
            set;
        }

        /// <summary>An identifier for the key. Name needs to match the name of the key used with the `azurerm_synapse_workspace_key` resource.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/synapse_workspace#key_name SynapseWorkspace#key_name}
        /// </remarks>
        [JsiiOptional]
        [JsiiProperty(name: "keyName", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
        public string? KeyName
        {
            get;
            set;
        }

        /// <summary>The User Assigned Identity ID to be used for accessing the Customer Managed Key for encryption.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/synapse_workspace#user_assigned_identity_id SynapseWorkspace#user_assigned_identity_id}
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
