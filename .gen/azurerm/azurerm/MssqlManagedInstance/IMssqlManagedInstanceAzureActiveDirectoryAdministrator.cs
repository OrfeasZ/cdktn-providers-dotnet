using Amazon.JSII.Runtime.Deputy;

#pragma warning disable CS0672,CS0809,CS1591

namespace azurerm.MssqlManagedInstance
{
    [JsiiInterface(nativeType: typeof(IMssqlManagedInstanceAzureActiveDirectoryAdministrator), fullyQualifiedName: "azurerm.mssqlManagedInstance.MssqlManagedInstanceAzureActiveDirectoryAdministrator")]
    public interface IMssqlManagedInstanceAzureActiveDirectoryAdministrator
    {
        /// <summary>The login username of the Azure AD Administrator of this SQL Managed Instance.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/mssql_managed_instance#login_username MssqlManagedInstance#login_username}
        /// </remarks>
        [JsiiProperty(name: "loginUsername", typeJson: "{\"primitive\":\"string\"}")]
        string LoginUsername
        {
            get;
        }

        /// <summary>The object ID of the Azure AD Administrator of this SQL Managed Instance.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/mssql_managed_instance#object_id MssqlManagedInstance#object_id}
        /// </remarks>
        [JsiiProperty(name: "objectId", typeJson: "{\"primitive\":\"string\"}")]
        string ObjectId
        {
            get;
        }

        /// <summary>The principal type of the Azure AD Administrator of this SQL Managed Instance.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/mssql_managed_instance#principal_type MssqlManagedInstance#principal_type}
        /// </remarks>
        [JsiiProperty(name: "principalType", typeJson: "{\"primitive\":\"string\"}")]
        string PrincipalType
        {
            get;
        }

        /// <summary>Whether only Azure AD authentication can be used to log in to this SQL Managed Instance.</summary>
        /// <remarks>
        /// When <c>true</c>, the <c>administrator_login</c> and <c>administrator_login_password</c> properties can be omitted.
        ///
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/mssql_managed_instance#azuread_authentication_only_enabled MssqlManagedInstance#azuread_authentication_only_enabled}
        /// <para>Type union: either bool or <see cref="Io.Cdktn.IResolvable" /></para>
        /// </remarks>
        [JsiiProperty(name: "azureadAuthenticationOnlyEnabled", typeJson: "{\"union\":{\"types\":[{\"primitive\":\"boolean\"},{\"fqn\":\"cdktn.IResolvable\"}]}}", isOptional: true)]
        [Amazon.JSII.Runtime.Deputy.JsiiOptional]
        object? AzureadAuthenticationOnlyEnabled
        {
            get
            {
                return null;
            }
        }

        /// <summary>The tenant ID of the Azure AD Administrator of this SQL Managed Instance.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/mssql_managed_instance#tenant_id MssqlManagedInstance#tenant_id}
        /// </remarks>
        [JsiiProperty(name: "tenantId", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
        [Amazon.JSII.Runtime.Deputy.JsiiOptional]
        string? TenantId
        {
            get
            {
                return null;
            }
        }

        [JsiiTypeProxy(nativeType: typeof(IMssqlManagedInstanceAzureActiveDirectoryAdministrator), fullyQualifiedName: "azurerm.mssqlManagedInstance.MssqlManagedInstanceAzureActiveDirectoryAdministrator")]
        internal sealed class _Proxy : DeputyBase, azurerm.MssqlManagedInstance.IMssqlManagedInstanceAzureActiveDirectoryAdministrator
        {
            private _Proxy(ByRefValue reference): base(reference)
            {
            }

            /// <summary>The login username of the Azure AD Administrator of this SQL Managed Instance.</summary>
            /// <remarks>
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/mssql_managed_instance#login_username MssqlManagedInstance#login_username}
            /// </remarks>
            [JsiiProperty(name: "loginUsername", typeJson: "{\"primitive\":\"string\"}")]
            public string LoginUsername
            {
                get => GetInstanceProperty<string>()!;
            }

            /// <summary>The object ID of the Azure AD Administrator of this SQL Managed Instance.</summary>
            /// <remarks>
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/mssql_managed_instance#object_id MssqlManagedInstance#object_id}
            /// </remarks>
            [JsiiProperty(name: "objectId", typeJson: "{\"primitive\":\"string\"}")]
            public string ObjectId
            {
                get => GetInstanceProperty<string>()!;
            }

            /// <summary>The principal type of the Azure AD Administrator of this SQL Managed Instance.</summary>
            /// <remarks>
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/mssql_managed_instance#principal_type MssqlManagedInstance#principal_type}
            /// </remarks>
            [JsiiProperty(name: "principalType", typeJson: "{\"primitive\":\"string\"}")]
            public string PrincipalType
            {
                get => GetInstanceProperty<string>()!;
            }

            /// <summary>Whether only Azure AD authentication can be used to log in to this SQL Managed Instance.</summary>
            /// <remarks>
            /// When <c>true</c>, the <c>administrator_login</c> and <c>administrator_login_password</c> properties can be omitted.
            ///
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/mssql_managed_instance#azuread_authentication_only_enabled MssqlManagedInstance#azuread_authentication_only_enabled}
            /// <para>Type union: either bool or <see cref="Io.Cdktn.IResolvable" /></para>
            /// </remarks>
            [JsiiOptional]
            [JsiiProperty(name: "azureadAuthenticationOnlyEnabled", typeJson: "{\"union\":{\"types\":[{\"primitive\":\"boolean\"},{\"fqn\":\"cdktn.IResolvable\"}]}}", isOptional: true)]
            public object? AzureadAuthenticationOnlyEnabled
            {
                get => GetInstanceProperty<object?>();
            }

            /// <summary>The tenant ID of the Azure AD Administrator of this SQL Managed Instance.</summary>
            /// <remarks>
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/mssql_managed_instance#tenant_id MssqlManagedInstance#tenant_id}
            /// </remarks>
            [JsiiOptional]
            [JsiiProperty(name: "tenantId", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
            public string? TenantId
            {
                get => GetInstanceProperty<string?>();
            }
        }
    }
}
