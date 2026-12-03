using Amazon.JSII.Runtime.Deputy;

#pragma warning disable CS0672,CS0809,CS1591

namespace azurerm.DevCenterProjectEnvironmentType
{
    [JsiiInterface(nativeType: typeof(IDevCenterProjectEnvironmentTypeUserRoleAssignment), fullyQualifiedName: "azurerm.devCenterProjectEnvironmentType.DevCenterProjectEnvironmentTypeUserRoleAssignment")]
    public interface IDevCenterProjectEnvironmentTypeUserRoleAssignment
    {
        /// <summary>A list of roles to assign to the `user_id`.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/dev_center_project_environment_type#roles DevCenterProjectEnvironmentType#roles}
        /// </remarks>
        [JsiiProperty(name: "roles", typeJson: "{\"collection\":{\"elementtype\":{\"primitive\":\"string\"},\"kind\":\"array\"}}")]
        string[] Roles
        {
            get;
        }

        /// <summary>The user object ID that is assigned roles.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/dev_center_project_environment_type#user_id DevCenterProjectEnvironmentType#user_id}
        /// </remarks>
        [JsiiProperty(name: "userId", typeJson: "{\"primitive\":\"string\"}")]
        string UserId
        {
            get;
        }

        [JsiiTypeProxy(nativeType: typeof(IDevCenterProjectEnvironmentTypeUserRoleAssignment), fullyQualifiedName: "azurerm.devCenterProjectEnvironmentType.DevCenterProjectEnvironmentTypeUserRoleAssignment")]
        internal sealed class _Proxy : DeputyBase, azurerm.DevCenterProjectEnvironmentType.IDevCenterProjectEnvironmentTypeUserRoleAssignment
        {
            private _Proxy(ByRefValue reference): base(reference)
            {
            }

            /// <summary>A list of roles to assign to the `user_id`.</summary>
            /// <remarks>
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/dev_center_project_environment_type#roles DevCenterProjectEnvironmentType#roles}
            /// </remarks>
            [JsiiProperty(name: "roles", typeJson: "{\"collection\":{\"elementtype\":{\"primitive\":\"string\"},\"kind\":\"array\"}}")]
            public string[] Roles
            {
                get => GetInstanceProperty<string[]>()!;
            }

            /// <summary>The user object ID that is assigned roles.</summary>
            /// <remarks>
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/dev_center_project_environment_type#user_id DevCenterProjectEnvironmentType#user_id}
            /// </remarks>
            [JsiiProperty(name: "userId", typeJson: "{\"primitive\":\"string\"}")]
            public string UserId
            {
                get => GetInstanceProperty<string>()!;
            }
        }
    }
}
