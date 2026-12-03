using Amazon.JSII.Runtime.Deputy;

#pragma warning disable CS0672,CS0809,CS1591

namespace azurerm.DevCenterCatalog
{
    [JsiiInterface(nativeType: typeof(IDevCenterCatalogCatalogGithub), fullyQualifiedName: "azurerm.devCenterCatalog.DevCenterCatalogCatalogGithub")]
    public interface IDevCenterCatalogCatalogGithub
    {
        /// <summary>The Git branch of the Dev Center Catalog.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/dev_center_catalog#branch DevCenterCatalog#branch}
        /// </remarks>
        [JsiiProperty(name: "branch", typeJson: "{\"primitive\":\"string\"}")]
        string Branch
        {
            get;
        }

        /// <summary>A reference to the Key Vault Secret containing a security token to authenticate to a Git repository.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/dev_center_catalog#key_vault_key_url DevCenterCatalog#key_vault_key_url}
        /// </remarks>
        [JsiiProperty(name: "keyVaultKeyUrl", typeJson: "{\"primitive\":\"string\"}")]
        string KeyVaultKeyUrl
        {
            get;
        }

        /// <summary>The folder where the catalog items can be found inside the repository.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/dev_center_catalog#path DevCenterCatalog#path}
        /// </remarks>
        [JsiiProperty(name: "path", typeJson: "{\"primitive\":\"string\"}")]
        string Path
        {
            get;
        }

        /// <summary>The Git URI of the Dev Center Catalog.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/dev_center_catalog#uri DevCenterCatalog#uri}
        /// </remarks>
        [JsiiProperty(name: "uri", typeJson: "{\"primitive\":\"string\"}")]
        string Uri
        {
            get;
        }

        [JsiiTypeProxy(nativeType: typeof(IDevCenterCatalogCatalogGithub), fullyQualifiedName: "azurerm.devCenterCatalog.DevCenterCatalogCatalogGithub")]
        internal sealed class _Proxy : DeputyBase, azurerm.DevCenterCatalog.IDevCenterCatalogCatalogGithub
        {
            private _Proxy(ByRefValue reference): base(reference)
            {
            }

            /// <summary>The Git branch of the Dev Center Catalog.</summary>
            /// <remarks>
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/dev_center_catalog#branch DevCenterCatalog#branch}
            /// </remarks>
            [JsiiProperty(name: "branch", typeJson: "{\"primitive\":\"string\"}")]
            public string Branch
            {
                get => GetInstanceProperty<string>()!;
            }

            /// <summary>A reference to the Key Vault Secret containing a security token to authenticate to a Git repository.</summary>
            /// <remarks>
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/dev_center_catalog#key_vault_key_url DevCenterCatalog#key_vault_key_url}
            /// </remarks>
            [JsiiProperty(name: "keyVaultKeyUrl", typeJson: "{\"primitive\":\"string\"}")]
            public string KeyVaultKeyUrl
            {
                get => GetInstanceProperty<string>()!;
            }

            /// <summary>The folder where the catalog items can be found inside the repository.</summary>
            /// <remarks>
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/dev_center_catalog#path DevCenterCatalog#path}
            /// </remarks>
            [JsiiProperty(name: "path", typeJson: "{\"primitive\":\"string\"}")]
            public string Path
            {
                get => GetInstanceProperty<string>()!;
            }

            /// <summary>The Git URI of the Dev Center Catalog.</summary>
            /// <remarks>
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/dev_center_catalog#uri DevCenterCatalog#uri}
            /// </remarks>
            [JsiiProperty(name: "uri", typeJson: "{\"primitive\":\"string\"}")]
            public string Uri
            {
                get => GetInstanceProperty<string>()!;
            }
        }
    }
}
