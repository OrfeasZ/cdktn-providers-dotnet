using Amazon.JSII.Runtime.Deputy;

#pragma warning disable CS0672,CS0809,CS1591

namespace azurerm.StorageAccount
{
    [JsiiInterface(nativeType: typeof(IStorageAccountImmutabilityPolicy), fullyQualifiedName: "azurerm.storageAccount.StorageAccountImmutabilityPolicy")]
    public interface IStorageAccountImmutabilityPolicy
    {
        /// <summary>When enabled, new blocks can be written to an append blob while maintaining immutability protection and compliance.</summary>
        /// <remarks>
        /// Only new blocks can be added and any existing blocks cannot be modified or deleted.
        ///
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/storage_account#allow_protected_append_writes StorageAccount#allow_protected_append_writes}
        /// <para>Type union: either bool or <see cref="Io.Cdktn.IResolvable" /></para>
        /// </remarks>
        [JsiiProperty(name: "allowProtectedAppendWrites", typeJson: "{\"union\":{\"types\":[{\"primitive\":\"boolean\"},{\"fqn\":\"cdktn.IResolvable\"}]}}")]
        object AllowProtectedAppendWrites
        {
            get;
        }

        /// <summary>The immutability period for the blobs in the container since the policy creation, in days.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/storage_account#period_since_creation_in_days StorageAccount#period_since_creation_in_days}
        /// </remarks>
        [JsiiProperty(name: "periodSinceCreationInDays", typeJson: "{\"primitive\":\"number\"}")]
        double PeriodSinceCreationInDays
        {
            get;
        }

        /// <summary>The mode of the policy.</summary>
        /// <remarks>
        /// <c>Disabled</c> state disables the policy, <c>Unlocked</c> state allows increase and decrease of immutability retention time and also allows toggling allowProtectedAppendWrites property, <c>Locked</c> state only allows the increase of the immutability retention time. A policy can only be created in a Disabled or Unlocked state and can be toggled between the two states. Only a policy in an Unlocked state can transition to a Locked state which cannot be reverted.
        ///
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/storage_account#state StorageAccount#state}
        /// </remarks>
        [JsiiProperty(name: "state", typeJson: "{\"primitive\":\"string\"}")]
        string State
        {
            get;
        }

        [JsiiTypeProxy(nativeType: typeof(IStorageAccountImmutabilityPolicy), fullyQualifiedName: "azurerm.storageAccount.StorageAccountImmutabilityPolicy")]
        internal sealed class _Proxy : DeputyBase, azurerm.StorageAccount.IStorageAccountImmutabilityPolicy
        {
            private _Proxy(ByRefValue reference): base(reference)
            {
            }

            /// <summary>When enabled, new blocks can be written to an append blob while maintaining immutability protection and compliance.</summary>
            /// <remarks>
            /// Only new blocks can be added and any existing blocks cannot be modified or deleted.
            ///
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/storage_account#allow_protected_append_writes StorageAccount#allow_protected_append_writes}
            /// <para>Type union: either bool or <see cref="Io.Cdktn.IResolvable" /></para>
            /// </remarks>
            [JsiiProperty(name: "allowProtectedAppendWrites", typeJson: "{\"union\":{\"types\":[{\"primitive\":\"boolean\"},{\"fqn\":\"cdktn.IResolvable\"}]}}")]
            public object AllowProtectedAppendWrites
            {
                get => GetInstanceProperty<object>()!;
            }

            /// <summary>The immutability period for the blobs in the container since the policy creation, in days.</summary>
            /// <remarks>
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/storage_account#period_since_creation_in_days StorageAccount#period_since_creation_in_days}
            /// </remarks>
            [JsiiProperty(name: "periodSinceCreationInDays", typeJson: "{\"primitive\":\"number\"}")]
            public double PeriodSinceCreationInDays
            {
                get => GetInstanceProperty<double>()!;
            }

            /// <summary>The mode of the policy.</summary>
            /// <remarks>
            /// <c>Disabled</c> state disables the policy, <c>Unlocked</c> state allows increase and decrease of immutability retention time and also allows toggling allowProtectedAppendWrites property, <c>Locked</c> state only allows the increase of the immutability retention time. A policy can only be created in a Disabled or Unlocked state and can be toggled between the two states. Only a policy in an Unlocked state can transition to a Locked state which cannot be reverted.
            ///
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/storage_account#state StorageAccount#state}
            /// </remarks>
            [JsiiProperty(name: "state", typeJson: "{\"primitive\":\"string\"}")]
            public string State
            {
                get => GetInstanceProperty<string>()!;
            }
        }
    }
}
