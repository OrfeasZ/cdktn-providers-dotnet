using Amazon.JSII.Runtime.Deputy;

#pragma warning disable CS0672,CS0809,CS1591

namespace azurerm.MssqlDatabase
{
    [JsiiInterface(nativeType: typeof(IMssqlDatabaseIdentity), fullyQualifiedName: "azurerm.mssqlDatabase.MssqlDatabaseIdentity")]
    public interface IMssqlDatabaseIdentity
    {
        /// <summary>A set of User Assigned Managed Identity IDs to assign to this resource.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/mssql_database#identity_ids MssqlDatabase#identity_ids}
        /// </remarks>
        [JsiiProperty(name: "identityIds", typeJson: "{\"collection\":{\"elementtype\":{\"primitive\":\"string\"},\"kind\":\"array\"}}")]
        string[] IdentityIds
        {
            get;
        }

        /// <summary>The type of Managed Service Identity to configure on this resource.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/mssql_database#type MssqlDatabase#type}
        /// </remarks>
        [JsiiProperty(name: "type", typeJson: "{\"primitive\":\"string\"}")]
        string Type
        {
            get;
        }

        [JsiiTypeProxy(nativeType: typeof(IMssqlDatabaseIdentity), fullyQualifiedName: "azurerm.mssqlDatabase.MssqlDatabaseIdentity")]
        internal sealed class _Proxy : DeputyBase, azurerm.MssqlDatabase.IMssqlDatabaseIdentity
        {
            private _Proxy(ByRefValue reference): base(reference)
            {
            }

            /// <summary>A set of User Assigned Managed Identity IDs to assign to this resource.</summary>
            /// <remarks>
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/mssql_database#identity_ids MssqlDatabase#identity_ids}
            /// </remarks>
            [JsiiProperty(name: "identityIds", typeJson: "{\"collection\":{\"elementtype\":{\"primitive\":\"string\"},\"kind\":\"array\"}}")]
            public string[] IdentityIds
            {
                get => GetInstanceProperty<string[]>()!;
            }

            /// <summary>The type of Managed Service Identity to configure on this resource.</summary>
            /// <remarks>
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/mssql_database#type MssqlDatabase#type}
            /// </remarks>
            [JsiiProperty(name: "type", typeJson: "{\"primitive\":\"string\"}")]
            public string Type
            {
                get => GetInstanceProperty<string>()!;
            }
        }
    }
}
