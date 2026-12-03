using Amazon.JSII.Runtime.Deputy;

#pragma warning disable CS0672,CS0809,CS1591

namespace azurerm.ResourcePolicyAssignment
{
    [JsiiInterface(nativeType: typeof(IResourcePolicyAssignmentResourceSelectorsSelectors), fullyQualifiedName: "azurerm.resourcePolicyAssignment.ResourcePolicyAssignmentResourceSelectorsSelectors")]
    public interface IResourcePolicyAssignmentResourceSelectorsSelectors
    {
        /// <summary>The characteristic which will narrow down the set of evaluated resources.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/resource_policy_assignment#kind ResourcePolicyAssignment#kind}
        /// </remarks>
        [JsiiProperty(name: "kind", typeJson: "{\"primitive\":\"string\"}")]
        string Kind
        {
            get;
        }

        /// <summary>A list of allowed values for the specified kind.</summary>
        /// <remarks>
        /// Cannot be used with <c>not_in</c>. Can contain up to 50 values.
        ///
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/resource_policy_assignment#in ResourcePolicyAssignment#in}
        /// </remarks>
        [JsiiProperty(name: "in", typeJson: "{\"collection\":{\"elementtype\":{\"primitive\":\"string\"},\"kind\":\"array\"}}", isOptional: true)]
        [Amazon.JSII.Runtime.Deputy.JsiiOptional]
        string[]? In
        {
            get
            {
                return null;
            }
        }

        /// <summary>A list of not-allowed values for the specified kind.</summary>
        /// <remarks>
        /// Cannot be used with <c>in</c>. Can contain up to 50 values.
        ///
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/resource_policy_assignment#not_in ResourcePolicyAssignment#not_in}
        /// </remarks>
        [JsiiProperty(name: "notIn", typeJson: "{\"collection\":{\"elementtype\":{\"primitive\":\"string\"},\"kind\":\"array\"}}", isOptional: true)]
        [Amazon.JSII.Runtime.Deputy.JsiiOptional]
        string[]? NotIn
        {
            get
            {
                return null;
            }
        }

        [JsiiTypeProxy(nativeType: typeof(IResourcePolicyAssignmentResourceSelectorsSelectors), fullyQualifiedName: "azurerm.resourcePolicyAssignment.ResourcePolicyAssignmentResourceSelectorsSelectors")]
        internal sealed class _Proxy : DeputyBase, azurerm.ResourcePolicyAssignment.IResourcePolicyAssignmentResourceSelectorsSelectors
        {
            private _Proxy(ByRefValue reference): base(reference)
            {
            }

            /// <summary>The characteristic which will narrow down the set of evaluated resources.</summary>
            /// <remarks>
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/resource_policy_assignment#kind ResourcePolicyAssignment#kind}
            /// </remarks>
            [JsiiProperty(name: "kind", typeJson: "{\"primitive\":\"string\"}")]
            public string Kind
            {
                get => GetInstanceProperty<string>()!;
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
                get => GetInstanceProperty<string[]?>();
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
                get => GetInstanceProperty<string[]?>();
            }
        }
    }
}
