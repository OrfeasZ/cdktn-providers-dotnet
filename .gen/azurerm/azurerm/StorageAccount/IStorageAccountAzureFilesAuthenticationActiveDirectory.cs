using Amazon.JSII.Runtime.Deputy;

#pragma warning disable CS0672,CS0809,CS1591

namespace azurerm.StorageAccount
{
    [JsiiInterface(nativeType: typeof(IStorageAccountAzureFilesAuthenticationActiveDirectory), fullyQualifiedName: "azurerm.storageAccount.StorageAccountAzureFilesAuthenticationActiveDirectory")]
    public interface IStorageAccountAzureFilesAuthenticationActiveDirectory
    {
        /// <summary>The domain GUID.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/storage_account#domain_guid StorageAccount#domain_guid}
        /// </remarks>
        [JsiiProperty(name: "domainGuid", typeJson: "{\"primitive\":\"string\"}")]
        string DomainGuid
        {
            get;
        }

        /// <summary>The primary domain that the AD DNS server is authoritative for.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/storage_account#domain_name StorageAccount#domain_name}
        /// </remarks>
        [JsiiProperty(name: "domainName", typeJson: "{\"primitive\":\"string\"}")]
        string DomainName
        {
            get;
        }

        /// <summary>The security identifier (SID).</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/storage_account#domain_sid StorageAccount#domain_sid}
        /// </remarks>
        [JsiiProperty(name: "domainSid", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
        [Amazon.JSII.Runtime.Deputy.JsiiOptional]
        string? DomainSid
        {
            get
            {
                return null;
            }
        }

        /// <summary>The Active Directory forest.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/storage_account#forest_name StorageAccount#forest_name}
        /// </remarks>
        [JsiiProperty(name: "forestName", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
        [Amazon.JSII.Runtime.Deputy.JsiiOptional]
        string? ForestName
        {
            get
            {
                return null;
            }
        }

        /// <summary>The NetBIOS domain name.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/storage_account#netbios_domain_name StorageAccount#netbios_domain_name}
        /// </remarks>
        [JsiiProperty(name: "netbiosDomainName", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
        [Amazon.JSII.Runtime.Deputy.JsiiOptional]
        string? NetbiosDomainName
        {
            get
            {
                return null;
            }
        }

        /// <summary>The security identifier (SID) for Azure Storage.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/storage_account#storage_sid StorageAccount#storage_sid}
        /// </remarks>
        [JsiiProperty(name: "storageSid", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
        [Amazon.JSII.Runtime.Deputy.JsiiOptional]
        string? StorageSid
        {
            get
            {
                return null;
            }
        }

        [JsiiTypeProxy(nativeType: typeof(IStorageAccountAzureFilesAuthenticationActiveDirectory), fullyQualifiedName: "azurerm.storageAccount.StorageAccountAzureFilesAuthenticationActiveDirectory")]
        internal sealed class _Proxy : DeputyBase, azurerm.StorageAccount.IStorageAccountAzureFilesAuthenticationActiveDirectory
        {
            private _Proxy(ByRefValue reference): base(reference)
            {
            }

            /// <summary>The domain GUID.</summary>
            /// <remarks>
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/storage_account#domain_guid StorageAccount#domain_guid}
            /// </remarks>
            [JsiiProperty(name: "domainGuid", typeJson: "{\"primitive\":\"string\"}")]
            public string DomainGuid
            {
                get => GetInstanceProperty<string>()!;
            }

            /// <summary>The primary domain that the AD DNS server is authoritative for.</summary>
            /// <remarks>
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/storage_account#domain_name StorageAccount#domain_name}
            /// </remarks>
            [JsiiProperty(name: "domainName", typeJson: "{\"primitive\":\"string\"}")]
            public string DomainName
            {
                get => GetInstanceProperty<string>()!;
            }

            /// <summary>The security identifier (SID).</summary>
            /// <remarks>
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/storage_account#domain_sid StorageAccount#domain_sid}
            /// </remarks>
            [JsiiOptional]
            [JsiiProperty(name: "domainSid", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
            public string? DomainSid
            {
                get => GetInstanceProperty<string?>();
            }

            /// <summary>The Active Directory forest.</summary>
            /// <remarks>
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/storage_account#forest_name StorageAccount#forest_name}
            /// </remarks>
            [JsiiOptional]
            [JsiiProperty(name: "forestName", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
            public string? ForestName
            {
                get => GetInstanceProperty<string?>();
            }

            /// <summary>The NetBIOS domain name.</summary>
            /// <remarks>
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/storage_account#netbios_domain_name StorageAccount#netbios_domain_name}
            /// </remarks>
            [JsiiOptional]
            [JsiiProperty(name: "netbiosDomainName", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
            public string? NetbiosDomainName
            {
                get => GetInstanceProperty<string?>();
            }

            /// <summary>The security identifier (SID) for Azure Storage.</summary>
            /// <remarks>
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/storage_account#storage_sid StorageAccount#storage_sid}
            /// </remarks>
            [JsiiOptional]
            [JsiiProperty(name: "storageSid", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
            public string? StorageSid
            {
                get => GetInstanceProperty<string?>();
            }
        }
    }
}
