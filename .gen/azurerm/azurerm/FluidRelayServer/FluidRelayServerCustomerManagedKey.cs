using Amazon.JSII.Runtime.Deputy;

#pragma warning disable CS0672,CS0809,CS1591

namespace azurerm.FluidRelayServer
{
    #pragma warning disable CS8618

    [JsiiByValue(fqn: "azurerm.fluidRelayServer.FluidRelayServerCustomerManagedKey")]
    public class FluidRelayServerCustomerManagedKey : azurerm.FluidRelayServer.IFluidRelayServerCustomerManagedKey
    {
        /// <summary>The Key Vault Key ID that will be used to encrypt the Fluid Relay Server.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/fluid_relay_server#key_vault_key_id FluidRelayServer#key_vault_key_id}
        /// </remarks>
        [JsiiProperty(name: "keyVaultKeyId", typeJson: "{\"primitive\":\"string\"}")]
        public string KeyVaultKeyId
        {
            get;
            set;
        }

        /// <summary>The User Assigned Managed Identity ID to be used for accessing the Customer Managed Key for encryption.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/fluid_relay_server#user_assigned_identity_id FluidRelayServer#user_assigned_identity_id}
        /// </remarks>
        [JsiiProperty(name: "userAssignedIdentityId", typeJson: "{\"primitive\":\"string\"}")]
        public string UserAssignedIdentityId
        {
            get;
            set;
        }
    }
}
