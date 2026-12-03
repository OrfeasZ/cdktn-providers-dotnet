using Amazon.JSII.Runtime.Deputy;

#pragma warning disable CS0672,CS0809,CS1591

namespace azurerm.StorageAccount
{
    [JsiiInterface(nativeType: typeof(IStorageAccountSharePropertiesSmb), fullyQualifiedName: "azurerm.storageAccount.StorageAccountSharePropertiesSmb")]
    public interface IStorageAccountSharePropertiesSmb
    {
        /// <summary>A set of SMB authentication methods.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/storage_account#authentication_types StorageAccount#authentication_types}
        /// </remarks>
        [JsiiProperty(name: "authenticationTypes", typeJson: "{\"collection\":{\"elementtype\":{\"primitive\":\"string\"},\"kind\":\"array\"}}", isOptional: true)]
        [Amazon.JSII.Runtime.Deputy.JsiiOptional]
        string[]? AuthenticationTypes
        {
            get
            {
                return null;
            }
        }

        /// <summary>A set of SMB channel encryption.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/storage_account#channel_encryption_type StorageAccount#channel_encryption_type}
        /// </remarks>
        [JsiiProperty(name: "channelEncryptionType", typeJson: "{\"collection\":{\"elementtype\":{\"primitive\":\"string\"},\"kind\":\"array\"}}", isOptional: true)]
        [Amazon.JSII.Runtime.Deputy.JsiiOptional]
        string[]? ChannelEncryptionType
        {
            get
            {
                return null;
            }
        }

        /// <summary>A set of Kerberos ticket encryption.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/storage_account#kerberos_ticket_encryption_type StorageAccount#kerberos_ticket_encryption_type}
        /// </remarks>
        [JsiiProperty(name: "kerberosTicketEncryptionType", typeJson: "{\"collection\":{\"elementtype\":{\"primitive\":\"string\"},\"kind\":\"array\"}}", isOptional: true)]
        [Amazon.JSII.Runtime.Deputy.JsiiOptional]
        string[]? KerberosTicketEncryptionType
        {
            get
            {
                return null;
            }
        }

        /// <summary>Whether multichannel is enabled. This is only supported on Premium Storage Accounts.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/storage_account#multichannel_enabled StorageAccount#multichannel_enabled}
        /// <para>Type union: either bool or <see cref="Io.Cdktn.IResolvable" /></para>
        /// </remarks>
        [JsiiProperty(name: "multichannelEnabled", typeJson: "{\"union\":{\"types\":[{\"primitive\":\"boolean\"},{\"fqn\":\"cdktn.IResolvable\"}]}}", isOptional: true)]
        [Amazon.JSII.Runtime.Deputy.JsiiOptional]
        object? MultichannelEnabled
        {
            get
            {
                return null;
            }
        }

        /// <summary>A set of SMB protocol versions.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/storage_account#versions StorageAccount#versions}
        /// </remarks>
        [JsiiProperty(name: "versions", typeJson: "{\"collection\":{\"elementtype\":{\"primitive\":\"string\"},\"kind\":\"array\"}}", isOptional: true)]
        [Amazon.JSII.Runtime.Deputy.JsiiOptional]
        string[]? Versions
        {
            get
            {
                return null;
            }
        }

        [JsiiTypeProxy(nativeType: typeof(IStorageAccountSharePropertiesSmb), fullyQualifiedName: "azurerm.storageAccount.StorageAccountSharePropertiesSmb")]
        internal sealed class _Proxy : DeputyBase, azurerm.StorageAccount.IStorageAccountSharePropertiesSmb
        {
            private _Proxy(ByRefValue reference): base(reference)
            {
            }

            /// <summary>A set of SMB authentication methods.</summary>
            /// <remarks>
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/storage_account#authentication_types StorageAccount#authentication_types}
            /// </remarks>
            [JsiiOptional]
            [JsiiProperty(name: "authenticationTypes", typeJson: "{\"collection\":{\"elementtype\":{\"primitive\":\"string\"},\"kind\":\"array\"}}", isOptional: true)]
            public string[]? AuthenticationTypes
            {
                get => GetInstanceProperty<string[]?>();
            }

            /// <summary>A set of SMB channel encryption.</summary>
            /// <remarks>
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/storage_account#channel_encryption_type StorageAccount#channel_encryption_type}
            /// </remarks>
            [JsiiOptional]
            [JsiiProperty(name: "channelEncryptionType", typeJson: "{\"collection\":{\"elementtype\":{\"primitive\":\"string\"},\"kind\":\"array\"}}", isOptional: true)]
            public string[]? ChannelEncryptionType
            {
                get => GetInstanceProperty<string[]?>();
            }

            /// <summary>A set of Kerberos ticket encryption.</summary>
            /// <remarks>
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/storage_account#kerberos_ticket_encryption_type StorageAccount#kerberos_ticket_encryption_type}
            /// </remarks>
            [JsiiOptional]
            [JsiiProperty(name: "kerberosTicketEncryptionType", typeJson: "{\"collection\":{\"elementtype\":{\"primitive\":\"string\"},\"kind\":\"array\"}}", isOptional: true)]
            public string[]? KerberosTicketEncryptionType
            {
                get => GetInstanceProperty<string[]?>();
            }

            /// <summary>Whether multichannel is enabled. This is only supported on Premium Storage Accounts.</summary>
            /// <remarks>
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/storage_account#multichannel_enabled StorageAccount#multichannel_enabled}
            /// <para>Type union: either bool or <see cref="Io.Cdktn.IResolvable" /></para>
            /// </remarks>
            [JsiiOptional]
            [JsiiProperty(name: "multichannelEnabled", typeJson: "{\"union\":{\"types\":[{\"primitive\":\"boolean\"},{\"fqn\":\"cdktn.IResolvable\"}]}}", isOptional: true)]
            public object? MultichannelEnabled
            {
                get => GetInstanceProperty<object?>();
            }

            /// <summary>A set of SMB protocol versions.</summary>
            /// <remarks>
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/storage_account#versions StorageAccount#versions}
            /// </remarks>
            [JsiiOptional]
            [JsiiProperty(name: "versions", typeJson: "{\"collection\":{\"elementtype\":{\"primitive\":\"string\"},\"kind\":\"array\"}}", isOptional: true)]
            public string[]? Versions
            {
                get => GetInstanceProperty<string[]?>();
            }
        }
    }
}
