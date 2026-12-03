using Amazon.JSII.Runtime.Deputy;

#pragma warning disable CS0672,CS0809,CS1591

namespace aws.ContinuumCollector
{
    [JsiiInterface(nativeType: typeof(IContinuumCollectorKubernetesClusterRole), fullyQualifiedName: "aws.continuumCollector.ContinuumCollectorKubernetesClusterRole")]
    public interface IContinuumCollectorKubernetesClusterRole
    {
        /// <summary>ARN of the IAM role that Continuum assumes to read Kubernetes cluster context.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/aws/6.75.0/docs/resources/continuum_collector#role_arn ContinuumCollector#role_arn}
        /// </remarks>
        [JsiiProperty(name: "roleArn", typeJson: "{\"primitive\":\"string\"}")]
        string RoleArn
        {
            get;
        }

        /// <summary>External ID that Continuum presents when assuming `role_arn`. The service does not return this value.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/aws/6.75.0/docs/resources/continuum_collector#external_id ContinuumCollector#external_id}
        /// </remarks>
        [JsiiProperty(name: "externalId", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
        [Amazon.JSII.Runtime.Deputy.JsiiOptional]
        string? ExternalId
        {
            get
            {
                return null;
            }
        }

        [JsiiTypeProxy(nativeType: typeof(IContinuumCollectorKubernetesClusterRole), fullyQualifiedName: "aws.continuumCollector.ContinuumCollectorKubernetesClusterRole")]
        internal sealed class _Proxy : DeputyBase, aws.ContinuumCollector.IContinuumCollectorKubernetesClusterRole
        {
            private _Proxy(ByRefValue reference): base(reference)
            {
            }

            /// <summary>ARN of the IAM role that Continuum assumes to read Kubernetes cluster context.</summary>
            /// <remarks>
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/aws/6.75.0/docs/resources/continuum_collector#role_arn ContinuumCollector#role_arn}
            /// </remarks>
            [JsiiProperty(name: "roleArn", typeJson: "{\"primitive\":\"string\"}")]
            public string RoleArn
            {
                get => GetInstanceProperty<string>()!;
            }

            /// <summary>External ID that Continuum presents when assuming `role_arn`. The service does not return this value.</summary>
            /// <remarks>
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/aws/6.75.0/docs/resources/continuum_collector#external_id ContinuumCollector#external_id}
            /// </remarks>
            [JsiiOptional]
            [JsiiProperty(name: "externalId", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
            public string? ExternalId
            {
                get => GetInstanceProperty<string?>();
            }
        }
    }
}
