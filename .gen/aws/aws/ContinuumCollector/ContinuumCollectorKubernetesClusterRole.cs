using Amazon.JSII.Runtime.Deputy;

#pragma warning disable CS0672,CS0809,CS1591

namespace aws.ContinuumCollector
{
    #pragma warning disable CS8618

    [JsiiByValue(fqn: "aws.continuumCollector.ContinuumCollectorKubernetesClusterRole")]
    public class ContinuumCollectorKubernetesClusterRole : aws.ContinuumCollector.IContinuumCollectorKubernetesClusterRole
    {
        /// <summary>ARN of the IAM role that Continuum assumes to read Kubernetes cluster context.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/aws/6.75.0/docs/resources/continuum_collector#role_arn ContinuumCollector#role_arn}
        /// </remarks>
        [JsiiProperty(name: "roleArn", typeJson: "{\"primitive\":\"string\"}")]
        public string RoleArn
        {
            get;
            set;
        }

        /// <summary>External ID that Continuum presents when assuming `role_arn`. The service does not return this value.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/aws/6.75.0/docs/resources/continuum_collector#external_id ContinuumCollector#external_id}
        /// </remarks>
        [JsiiOptional]
        [JsiiProperty(name: "externalId", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
        public string? ExternalId
        {
            get;
            set;
        }
    }
}
