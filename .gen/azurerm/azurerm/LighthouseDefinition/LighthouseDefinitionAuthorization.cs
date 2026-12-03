using Amazon.JSII.Runtime.Deputy;

#pragma warning disable CS0672,CS0809,CS1591

namespace azurerm.LighthouseDefinition
{
    #pragma warning disable CS8618

    [JsiiByValue(fqn: "azurerm.lighthouseDefinition.LighthouseDefinitionAuthorization")]
    public class LighthouseDefinitionAuthorization : azurerm.LighthouseDefinition.ILighthouseDefinitionAuthorization
    {
        /// <summary>Principal ID of the security group/Service Principal/user that would be assigned permissions to the projected subscription.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/lighthouse_definition#principal_id LighthouseDefinition#principal_id}
        /// </remarks>
        [JsiiProperty(name: "principalId", typeJson: "{\"primitive\":\"string\"}")]
        public string PrincipalId
        {
            get;
            set;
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
            get;
            set;
        }

        /// <summary>The set of Role Definition IDs which define all the permissions that the principal ID can assign.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/lighthouse_definition#delegated_role_definition_ids LighthouseDefinition#delegated_role_definition_ids}
        /// </remarks>
        [JsiiOptional]
        [JsiiProperty(name: "delegatedRoleDefinitionIds", typeJson: "{\"collection\":{\"elementtype\":{\"primitive\":\"string\"},\"kind\":\"array\"}}", isOptional: true)]
        public string[]? DelegatedRoleDefinitionIds
        {
            get;
            set;
        }

        /// <summary>The display name of the security group/Service Principal/user that would be assigned permissions to the projected subscription.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/lighthouse_definition#principal_display_name LighthouseDefinition#principal_display_name}
        /// </remarks>
        [JsiiOptional]
        [JsiiProperty(name: "principalDisplayName", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
        public string? PrincipalDisplayName
        {
            get;
            set;
        }
    }
}
