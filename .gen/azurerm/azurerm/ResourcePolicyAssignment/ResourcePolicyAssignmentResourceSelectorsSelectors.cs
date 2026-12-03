using Amazon.JSII.Runtime.Deputy;

#pragma warning disable CS0672,CS0809,CS1591

namespace azurerm.ResourcePolicyAssignment
{
    #pragma warning disable CS8618

    [JsiiByValue(fqn: "azurerm.resourcePolicyAssignment.ResourcePolicyAssignmentResourceSelectorsSelectors")]
    public class ResourcePolicyAssignmentResourceSelectorsSelectors : azurerm.ResourcePolicyAssignment.IResourcePolicyAssignmentResourceSelectorsSelectors
    {
        /// <summary>The characteristic which will narrow down the set of evaluated resources.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/resource_policy_assignment#kind ResourcePolicyAssignment#kind}
        /// </remarks>
        [JsiiProperty(name: "kind", typeJson: "{\"primitive\":\"string\"}")]
        public string Kind
        {
            get;
            set;
        }

        /// <summary>A list of allowed values for the specified kind.</summary>
        /// <remarks>
        /// Cannot be used with <c>not_in</c>. Can contain up to 50 values.
        ///
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/resource_policy_assignment#in ResourcePolicyAssignment#in}
        /// </remarks>
        [JsiiOptional]
        [JsiiProperty(name: "in", typeJson: "{\"collection\":{\"elementtype\":{\"primitive\":\"string\"},\"kind\":\"array\"}}", isOptional: true)]
        public string[]? In
        {
            get;
            set;
        }

        /// <summary>A list of not-allowed values for the specified kind.</summary>
        /// <remarks>
        /// Cannot be used with <c>in</c>. Can contain up to 50 values.
        ///
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/resource_policy_assignment#not_in ResourcePolicyAssignment#not_in}
        /// </remarks>
        [JsiiOptional]
        [JsiiProperty(name: "notIn", typeJson: "{\"collection\":{\"elementtype\":{\"primitive\":\"string\"},\"kind\":\"array\"}}", isOptional: true)]
        public string[]? NotIn
        {
            get;
            set;
        }
    }
}
