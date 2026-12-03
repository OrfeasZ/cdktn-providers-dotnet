using Amazon.JSII.Runtime.Deputy;

#pragma warning disable CS0672,CS0809,CS1591

namespace azurerm.StorageAccount
{
    #pragma warning disable CS8618

    [JsiiByValue(fqn: "azurerm.storageAccount.StorageAccountImmutabilityPolicy")]
    public class StorageAccountImmutabilityPolicy : azurerm.StorageAccount.IStorageAccountImmutabilityPolicy
    {
        private object _allowProtectedAppendWrites;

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
            get => _allowProtectedAppendWrites;
            set
            {
                if (Amazon.JSII.Runtime.Configuration.RuntimeTypeChecking)
                {
                    switch (value)
                    {
                        case bool cast_cd4240:
                            break;
                        case Io.Cdktn.IResolvable cast_cd4240:
                            break;
                        case Amazon.JSII.Runtime.Deputy.AnonymousObject cast_cd4240:
                            // Not enough information to type-check...
                            break;
                        case null:
                            throw new System.ArgumentException($"Expected {nameof(value)} to be one of: bool, {typeof(Io.Cdktn.IResolvable).FullName}; received null", nameof(value));
                        default:
                            throw new System.ArgumentException($"Expected {nameof(value)} to be one of: bool, {typeof(Io.Cdktn.IResolvable).FullName}; received {value.GetType().FullName}", nameof(value));
                    }
                }
                _allowProtectedAppendWrites = value;
            }
        }

        /// <summary>The immutability period for the blobs in the container since the policy creation, in days.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/storage_account#period_since_creation_in_days StorageAccount#period_since_creation_in_days}
        /// </remarks>
        [JsiiProperty(name: "periodSinceCreationInDays", typeJson: "{\"primitive\":\"number\"}")]
        public double PeriodSinceCreationInDays
        {
            get;
            set;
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
            get;
            set;
        }
    }
}
