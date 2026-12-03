using Amazon.JSII.Runtime.Deputy;

#pragma warning disable CS0672,CS0809,CS1591

namespace azurerm.LighthouseDefinition
{
    [JsiiInterface(nativeType: typeof(ILighthouseDefinitionAuthorization), fullyQualifiedName: "azurerm.lighthouseDefinition.LighthouseDefinitionAuthorization")]
    public interface ILighthouseDefinitionAuthorization
    {
        /// <summary>Principal ID of the security group/Service Principal/user that would be assigned permissions to the projected subscription.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/lighthouse_definition#principal_id LighthouseDefinition#principal_id}
        /// </remarks>
        [JsiiProperty(name: "principalId", typeJson: "{\"primitive\":\"string\"}")]
        string PrincipalId
        {
            get;
        }

        /// <summary>The Role Definition identifier.</summary>
        /// <remarks>
        /// This role will define the permissions that are granted to the principal. This cannot be an <c>Owner</c> role.
        ///
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/lighthouse_definition#role_definition_id LighthouseDefinition#role_definition_id}
        /// </remarks>
        [JsiiProperty(name: "roleDefinitionId", typeJson: "{\"primitive\":\"string\"}")]
        string RoleDefinitionId
        {
            get;
        }

        /// <summary>The set of Role Definition IDs which define all the permissions that the principal ID can assign.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/lighthouse_definition#delegated_role_definition_ids LighthouseDefinition#delegated_role_definition_ids}
        /// </remarks>
        [JsiiProperty(name: "delegatedRoleDefinitionIds", typeJson: "{\"collection\":{\"elementtype\":{\"primitive\":\"string\"},\"kind\":\"array\"}}", isOptional: true)]
        [Amazon.JSII.Runtime.Deputy.JsiiOptional]
        string[]? DelegatedRoleDefinitionIds
        {
            get
            {
                return null;
            }
        }

        /// <summary>The display name of the security group/Service Principal/user that would be assigned permissions to the projected subscription.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/lighthouse_definition#principal_display_name LighthouseDefinition#principal_display_name}
        /// </remarks>
        [JsiiProperty(name: "principalDisplayName", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
        [Amazon.JSII.Runtime.Deputy.JsiiOptional]
        string? PrincipalDisplayName
        {
            get
            {
                return null;
            }
        }

        [JsiiTypeProxy(nativeType: typeof(ILighthouseDefinitionAuthorization), fullyQualifiedName: "azurerm.lighthouseDefinition.LighthouseDefinitionAuthorization")]
        internal sealed class _Proxy : DeputyBase, azurerm.LighthouseDefinition.ILighthouseDefinitionAuthorization
        {
            private _Proxy(ByRefValue reference): base(reference)
            {
            }

            /// <summary>Principal ID of the security group/Service Principal/user that would be assigned permissions to the projected subscription.</summary>
            /// <remarks>
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/lighthouse_definition#principal_id LighthouseDefinition#principal_id}
            /// </remarks>
            [JsiiProperty(name: "principalId", typeJson: "{\"primitive\":\"string\"}")]
            public string PrincipalId
            {
                get => GetInstanceProperty<string>()!;
            }

            /// <summary>The Role Definition identifier.</summary>
            /// <remarks>
            /// This role will define the permissions that are granted to the principal. This cannot be an <c>Owner</c> role.
            ///
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/lighthouse_definition#role_definition_id LighthouseDefinition#role_definition_id}
            /// </remarks>
            [JsiiProperty(name: "roleDefinitionId", typeJson: "{\"primitive\":\"string\"}")]
            public string RoleDefinitionId
            {
                get => GetInstanceProperty<string>()!;
            }

            /// <summary>The set of Role Definition IDs which define all the permissions that the principal ID can assign.</summary>
            /// <remarks>
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/lighthouse_definition#delegated_role_definition_ids LighthouseDefinition#delegated_role_definition_ids}
            /// </remarks>
            [JsiiOptional]
            [JsiiProperty(name: "delegatedRoleDefinitionIds", typeJson: "{\"collection\":{\"elementtype\":{\"primitive\":\"string\"},\"kind\":\"array\"}}", isOptional: true)]
            public string[]? DelegatedRoleDefinitionIds
            {
                get => GetInstanceProperty<string[]?>();
            }

            /// <summary>The display name of the security group/Service Principal/user that would be assigned permissions to the projected subscription.</summary>
            /// <remarks>
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/lighthouse_definition#principal_display_name LighthouseDefinition#principal_display_name}
            /// </remarks>
            [JsiiOptional]
            [JsiiProperty(name: "principalDisplayName", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
            public string? PrincipalDisplayName
            {
                get => GetInstanceProperty<string?>();
            }
        }
    }
}
