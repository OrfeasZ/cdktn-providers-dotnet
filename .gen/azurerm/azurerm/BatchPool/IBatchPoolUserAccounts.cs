using Amazon.JSII.Runtime.Deputy;

#pragma warning disable CS0672,CS0809,CS1591

namespace azurerm.BatchPool
{
    [JsiiInterface(nativeType: typeof(IBatchPoolUserAccounts), fullyQualifiedName: "azurerm.batchPool.BatchPoolUserAccounts")]
    public interface IBatchPoolUserAccounts
    {
        /// <summary>The elevation level of the user account.</summary>
        /// <remarks>
        /// <c>NonAdmin</c> - The auto user is a standard user without elevated access. <c>Admin</c> - The auto user is a user with elevated access and operates with full Administrator permissions.
        ///
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/batch_pool#elevation_level BatchPool#elevation_level}
        /// </remarks>
        [JsiiProperty(name: "elevationLevel", typeJson: "{\"primitive\":\"string\"}")]
        string ElevationLevel
        {
            get;
        }

        /// <summary>The name of the user account.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/batch_pool#name BatchPool#name}
        /// </remarks>
        [JsiiProperty(name: "name", typeJson: "{\"primitive\":\"string\"}")]
        string Name
        {
            get;
        }

        /// <summary>The password for the user account.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/batch_pool#password BatchPool#password}
        /// </remarks>
        [JsiiProperty(name: "password", typeJson: "{\"primitive\":\"string\"}")]
        string Password
        {
            get;
        }

        /// <summary>linux_user_configuration block.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/batch_pool#linux_user_configuration BatchPool#linux_user_configuration}
        /// <para>Type union: either <see cref="Io.Cdktn.IResolvable" /> or (<see cref="azurerm.BatchPool.IBatchPoolUserAccountsLinuxUserConfiguration" />)[]</para>
        /// </remarks>
        [JsiiProperty(name: "linuxUserConfiguration", typeJson: "{\"union\":{\"types\":[{\"fqn\":\"cdktn.IResolvable\"},{\"collection\":{\"elementtype\":{\"fqn\":\"azurerm.batchPool.BatchPoolUserAccountsLinuxUserConfiguration\"},\"kind\":\"array\"}}]}}", isOptional: true)]
        [Amazon.JSII.Runtime.Deputy.JsiiOptional]
        object? LinuxUserConfiguration
        {
            get
            {
                return null;
            }
        }

        /// <summary>windows_user_configuration block.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/batch_pool#windows_user_configuration BatchPool#windows_user_configuration}
        /// <para>Type union: either <see cref="Io.Cdktn.IResolvable" /> or (<see cref="azurerm.BatchPool.IBatchPoolUserAccountsWindowsUserConfiguration" />)[]</para>
        /// </remarks>
        [JsiiProperty(name: "windowsUserConfiguration", typeJson: "{\"union\":{\"types\":[{\"fqn\":\"cdktn.IResolvable\"},{\"collection\":{\"elementtype\":{\"fqn\":\"azurerm.batchPool.BatchPoolUserAccountsWindowsUserConfiguration\"},\"kind\":\"array\"}}]}}", isOptional: true)]
        [Amazon.JSII.Runtime.Deputy.JsiiOptional]
        object? WindowsUserConfiguration
        {
            get
            {
                return null;
            }
        }

        [JsiiTypeProxy(nativeType: typeof(IBatchPoolUserAccounts), fullyQualifiedName: "azurerm.batchPool.BatchPoolUserAccounts")]
        internal sealed class _Proxy : DeputyBase, azurerm.BatchPool.IBatchPoolUserAccounts
        {
            private _Proxy(ByRefValue reference): base(reference)
            {
            }

            /// <summary>The elevation level of the user account.</summary>
            /// <remarks>
            /// <c>NonAdmin</c> - The auto user is a standard user without elevated access. <c>Admin</c> - The auto user is a user with elevated access and operates with full Administrator permissions.
            ///
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/batch_pool#elevation_level BatchPool#elevation_level}
            /// </remarks>
            [JsiiProperty(name: "elevationLevel", typeJson: "{\"primitive\":\"string\"}")]
            public string ElevationLevel
            {
                get => GetInstanceProperty<string>()!;
            }

            /// <summary>The name of the user account.</summary>
            /// <remarks>
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/batch_pool#name BatchPool#name}
            /// </remarks>
            [JsiiProperty(name: "name", typeJson: "{\"primitive\":\"string\"}")]
            public string Name
            {
                get => GetInstanceProperty<string>()!;
            }

            /// <summary>The password for the user account.</summary>
            /// <remarks>
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/batch_pool#password BatchPool#password}
            /// </remarks>
            [JsiiProperty(name: "password", typeJson: "{\"primitive\":\"string\"}")]
            public string Password
            {
                get => GetInstanceProperty<string>()!;
            }

            /// <summary>linux_user_configuration block.</summary>
            /// <remarks>
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/batch_pool#linux_user_configuration BatchPool#linux_user_configuration}
            /// <para>Type union: either <see cref="Io.Cdktn.IResolvable" /> or (<see cref="azurerm.BatchPool.IBatchPoolUserAccountsLinuxUserConfiguration" />)[]</para>
            /// </remarks>
            [JsiiOptional]
            [JsiiProperty(name: "linuxUserConfiguration", typeJson: "{\"union\":{\"types\":[{\"fqn\":\"cdktn.IResolvable\"},{\"collection\":{\"elementtype\":{\"fqn\":\"azurerm.batchPool.BatchPoolUserAccountsLinuxUserConfiguration\"},\"kind\":\"array\"}}]}}", isOptional: true)]
            public object? LinuxUserConfiguration
            {
                get => GetInstanceProperty<object?>();
            }

            /// <summary>windows_user_configuration block.</summary>
            /// <remarks>
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/batch_pool#windows_user_configuration BatchPool#windows_user_configuration}
            /// <para>Type union: either <see cref="Io.Cdktn.IResolvable" /> or (<see cref="azurerm.BatchPool.IBatchPoolUserAccountsWindowsUserConfiguration" />)[]</para>
            /// </remarks>
            [JsiiOptional]
            [JsiiProperty(name: "windowsUserConfiguration", typeJson: "{\"union\":{\"types\":[{\"fqn\":\"cdktn.IResolvable\"},{\"collection\":{\"elementtype\":{\"fqn\":\"azurerm.batchPool.BatchPoolUserAccountsWindowsUserConfiguration\"},\"kind\":\"array\"}}]}}", isOptional: true)]
            public object? WindowsUserConfiguration
            {
                get => GetInstanceProperty<object?>();
            }
        }
    }
}
