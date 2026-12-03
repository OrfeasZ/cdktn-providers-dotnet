using Amazon.JSII.Runtime.Deputy;

#pragma warning disable CS0672,CS0809,CS1591

namespace azurerm.KeyVaultCertificate
{
    [JsiiInterface(nativeType: typeof(IKeyVaultCertificateCertificatePolicyLifetimeActionTrigger), fullyQualifiedName: "azurerm.keyVaultCertificate.KeyVaultCertificateCertificatePolicyLifetimeActionTrigger")]
    public interface IKeyVaultCertificateCertificatePolicyLifetimeActionTrigger
    {
        /// <summary>The number of days before the Certificate expires that the action associated with this Trigger should run.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/key_vault_certificate#days_before_expiry KeyVaultCertificate#days_before_expiry}
        /// </remarks>
        [JsiiProperty(name: "daysBeforeExpiry", typeJson: "{\"primitive\":\"number\"}", isOptional: true)]
        [Amazon.JSII.Runtime.Deputy.JsiiOptional]
        double? DaysBeforeExpiry
        {
            get
            {
                return null;
            }
        }

        /// <summary>The percentage at which during the Certificates Lifetime the action associated with this Trigger should run.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/key_vault_certificate#lifetime_percentage KeyVaultCertificate#lifetime_percentage}
        /// </remarks>
        [JsiiProperty(name: "lifetimePercentage", typeJson: "{\"primitive\":\"number\"}", isOptional: true)]
        [Amazon.JSII.Runtime.Deputy.JsiiOptional]
        double? LifetimePercentage
        {
            get
            {
                return null;
            }
        }

        [JsiiTypeProxy(nativeType: typeof(IKeyVaultCertificateCertificatePolicyLifetimeActionTrigger), fullyQualifiedName: "azurerm.keyVaultCertificate.KeyVaultCertificateCertificatePolicyLifetimeActionTrigger")]
        internal sealed class _Proxy : DeputyBase, azurerm.KeyVaultCertificate.IKeyVaultCertificateCertificatePolicyLifetimeActionTrigger
        {
            private _Proxy(ByRefValue reference): base(reference)
            {
            }

            /// <summary>The number of days before the Certificate expires that the action associated with this Trigger should run.</summary>
            /// <remarks>
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/key_vault_certificate#days_before_expiry KeyVaultCertificate#days_before_expiry}
            /// </remarks>
            [JsiiOptional]
            [JsiiProperty(name: "daysBeforeExpiry", typeJson: "{\"primitive\":\"number\"}", isOptional: true)]
            public double? DaysBeforeExpiry
            {
                get => GetInstanceProperty<double?>();
            }

            /// <summary>The percentage at which during the Certificates Lifetime the action associated with this Trigger should run.</summary>
            /// <remarks>
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/key_vault_certificate#lifetime_percentage KeyVaultCertificate#lifetime_percentage}
            /// </remarks>
            [JsiiOptional]
            [JsiiProperty(name: "lifetimePercentage", typeJson: "{\"primitive\":\"number\"}", isOptional: true)]
            public double? LifetimePercentage
            {
                get => GetInstanceProperty<double?>();
            }
        }
    }
}
