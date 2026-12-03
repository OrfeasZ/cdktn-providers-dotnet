using Amazon.JSII.Runtime.Deputy;

#pragma warning disable CS0672,CS0809,CS1591

namespace azurerm.FluidRelayServer
{
    [JsiiInterface(nativeType: typeof(IFluidRelayServerCustomerManagedKey), fullyQualifiedName: "azurerm.fluidRelayServer.FluidRelayServerCustomerManagedKey")]
    public interface IFluidRelayServerCustomerManagedKey
    {
        /// <summary>The Key Vault Key ID that will be used to encrypt the Fluid Relay Server.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/fluid_relay_server#key_vault_key_id FluidRelayServer#key_vault_key_id}
        /// </remarks>
        [JsiiProperty(name: "keyVaultKeyId", typeJson: "{\"primitive\":\"string\"}")]
        string KeyVaultKeyId
        {
            get;
        }

        /// <summary>The User Assigned Managed Identity ID to be used for accessing the Customer Managed Key for encryption.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/fluid_relay_server#user_assigned_identity_id FluidRelayServer#user_assigned_identity_id}
        /// </remarks>
        [JsiiProperty(name: "userAssignedIdentityId", typeJson: "{\"primitive\":\"string\"}")]
        string UserAssignedIdentityId
        {
            get;
        }

        [JsiiTypeProxy(nativeType: typeof(IFluidRelayServerCustomerManagedKey), fullyQualifiedName: "azurerm.fluidRelayServer.FluidRelayServerCustomerManagedKey")]
        internal sealed class _Proxy : DeputyBase, azurerm.FluidRelayServer.IFluidRelayServerCustomerManagedKey
        {
            private _Proxy(ByRefValue reference): base(reference)
            {
            }

            /// <summary>The Key Vault Key ID that will be used to encrypt the Fluid Relay Server.</summary>
            /// <remarks>
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/fluid_relay_server#key_vault_key_id FluidRelayServer#key_vault_key_id}
            /// </remarks>
            [JsiiProperty(name: "keyVaultKeyId", typeJson: "{\"primitive\":\"string\"}")]
            public string KeyVaultKeyId
            {
                get => GetInstanceProperty<string>()!;
            }

            /// <summary>The User Assigned Managed Identity ID to be used for accessing the Customer Managed Key for encryption.</summary>
            /// <remarks>
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/fluid_relay_server#user_assigned_identity_id FluidRelayServer#user_assigned_identity_id}
            /// </remarks>
            [JsiiProperty(name: "userAssignedIdentityId", typeJson: "{\"primitive\":\"string\"}")]
            public string UserAssignedIdentityId
            {
                get => GetInstanceProperty<string>()!;
            }
        }
    }
}
