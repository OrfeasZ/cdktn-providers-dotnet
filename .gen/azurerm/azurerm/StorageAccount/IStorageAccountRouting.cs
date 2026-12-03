using Amazon.JSII.Runtime.Deputy;

#pragma warning disable CS0672,CS0809,CS1591

namespace azurerm.StorageAccount
{
    [JsiiInterface(nativeType: typeof(IStorageAccountRouting), fullyQualifiedName: "azurerm.storageAccount.StorageAccountRouting")]
    public interface IStorageAccountRouting
    {
        /// <summary>The kind of network routing opted by the user.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/storage_account#choice StorageAccount#choice}
        /// </remarks>
        [JsiiProperty(name: "choice", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
        [Amazon.JSII.Runtime.Deputy.JsiiOptional]
        string? Choice
        {
            get
            {
                return null;
            }
        }

        /// <summary>Whether internet routing storage endpoints should be published.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/storage_account#publish_internet_endpoints StorageAccount#publish_internet_endpoints}
        /// <para>Type union: either bool or <see cref="Io.Cdktn.IResolvable" /></para>
        /// </remarks>
        [JsiiProperty(name: "publishInternetEndpoints", typeJson: "{\"union\":{\"types\":[{\"primitive\":\"boolean\"},{\"fqn\":\"cdktn.IResolvable\"}]}}", isOptional: true)]
        [Amazon.JSII.Runtime.Deputy.JsiiOptional]
        object? PublishInternetEndpoints
        {
            get
            {
                return null;
            }
        }

        /// <summary>Whether Microsoft routing storage endpoints should be published.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/storage_account#publish_microsoft_endpoints StorageAccount#publish_microsoft_endpoints}
        /// <para>Type union: either bool or <see cref="Io.Cdktn.IResolvable" /></para>
        /// </remarks>
        [JsiiProperty(name: "publishMicrosoftEndpoints", typeJson: "{\"union\":{\"types\":[{\"primitive\":\"boolean\"},{\"fqn\":\"cdktn.IResolvable\"}]}}", isOptional: true)]
        [Amazon.JSII.Runtime.Deputy.JsiiOptional]
        object? PublishMicrosoftEndpoints
        {
            get
            {
                return null;
            }
        }

        [JsiiTypeProxy(nativeType: typeof(IStorageAccountRouting), fullyQualifiedName: "azurerm.storageAccount.StorageAccountRouting")]
        internal sealed class _Proxy : DeputyBase, azurerm.StorageAccount.IStorageAccountRouting
        {
            private _Proxy(ByRefValue reference): base(reference)
            {
            }

            /// <summary>The kind of network routing opted by the user.</summary>
            /// <remarks>
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/storage_account#choice StorageAccount#choice}
            /// </remarks>
            [JsiiOptional]
            [JsiiProperty(name: "choice", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
            public string? Choice
            {
                get => GetInstanceProperty<string?>();
            }

            /// <summary>Whether internet routing storage endpoints should be published.</summary>
            /// <remarks>
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/storage_account#publish_internet_endpoints StorageAccount#publish_internet_endpoints}
            /// <para>Type union: either bool or <see cref="Io.Cdktn.IResolvable" /></para>
            /// </remarks>
            [JsiiOptional]
            [JsiiProperty(name: "publishInternetEndpoints", typeJson: "{\"union\":{\"types\":[{\"primitive\":\"boolean\"},{\"fqn\":\"cdktn.IResolvable\"}]}}", isOptional: true)]
            public object? PublishInternetEndpoints
            {
                get => GetInstanceProperty<object?>();
            }

            /// <summary>Whether Microsoft routing storage endpoints should be published.</summary>
            /// <remarks>
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/storage_account#publish_microsoft_endpoints StorageAccount#publish_microsoft_endpoints}
            /// <para>Type union: either bool or <see cref="Io.Cdktn.IResolvable" /></para>
            /// </remarks>
            [JsiiOptional]
            [JsiiProperty(name: "publishMicrosoftEndpoints", typeJson: "{\"union\":{\"types\":[{\"primitive\":\"boolean\"},{\"fqn\":\"cdktn.IResolvable\"}]}}", isOptional: true)]
            public object? PublishMicrosoftEndpoints
            {
                get => GetInstanceProperty<object?>();
            }
        }
    }
}
