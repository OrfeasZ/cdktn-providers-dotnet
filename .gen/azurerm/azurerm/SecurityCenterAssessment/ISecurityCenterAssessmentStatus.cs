using Amazon.JSII.Runtime.Deputy;

#pragma warning disable CS0672,CS0809,CS1591

namespace azurerm.SecurityCenterAssessment
{
    [JsiiInterface(nativeType: typeof(ISecurityCenterAssessmentStatus), fullyQualifiedName: "azurerm.securityCenterAssessment.SecurityCenterAssessmentStatus")]
    public interface ISecurityCenterAssessmentStatus
    {
        /// <summary>The programmatic code of the assessment status.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/security_center_assessment#code SecurityCenterAssessment#code}
        /// </remarks>
        [JsiiProperty(name: "code", typeJson: "{\"primitive\":\"string\"}")]
        string Code
        {
            get;
        }

        /// <summary>The cause of the assessment status.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/security_center_assessment#cause SecurityCenterAssessment#cause}
        /// </remarks>
        [JsiiProperty(name: "cause", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
        [Amazon.JSII.Runtime.Deputy.JsiiOptional]
        string? Cause
        {
            get
            {
                return null;
            }
        }

        /// <summary>The human readable description of the assessment status.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/security_center_assessment#description SecurityCenterAssessment#description}
        /// </remarks>
        [JsiiProperty(name: "description", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
        [Amazon.JSII.Runtime.Deputy.JsiiOptional]
        string? Description
        {
            get
            {
                return null;
            }
        }

        [JsiiTypeProxy(nativeType: typeof(ISecurityCenterAssessmentStatus), fullyQualifiedName: "azurerm.securityCenterAssessment.SecurityCenterAssessmentStatus")]
        internal sealed class _Proxy : DeputyBase, azurerm.SecurityCenterAssessment.ISecurityCenterAssessmentStatus
        {
            private _Proxy(ByRefValue reference): base(reference)
            {
            }

            /// <summary>The programmatic code of the assessment status.</summary>
            /// <remarks>
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/security_center_assessment#code SecurityCenterAssessment#code}
            /// </remarks>
            [JsiiProperty(name: "code", typeJson: "{\"primitive\":\"string\"}")]
            public string Code
            {
                get => GetInstanceProperty<string>()!;
            }

            /// <summary>The cause of the assessment status.</summary>
            /// <remarks>
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/security_center_assessment#cause SecurityCenterAssessment#cause}
            /// </remarks>
            [JsiiOptional]
            [JsiiProperty(name: "cause", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
            public string? Cause
            {
                get => GetInstanceProperty<string?>();
            }

            /// <summary>The human readable description of the assessment status.</summary>
            /// <remarks>
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/security_center_assessment#description SecurityCenterAssessment#description}
            /// </remarks>
            [JsiiOptional]
            [JsiiProperty(name: "description", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
            public string? Description
            {
                get => GetInstanceProperty<string?>();
            }
        }
    }
}
