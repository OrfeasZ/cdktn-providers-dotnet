using Amazon.JSII.Runtime.Deputy;

#pragma warning disable CS0672,CS0809,CS1591

namespace oci.PsqlDbSystem
{
    [JsiiInterface(nativeType: typeof(IPsqlDbSystemManagementPolicyAutoscalingPolicyTargetsPoliciesRules), fullyQualifiedName: "oci.psqlDbSystem.PsqlDbSystemManagementPolicyAutoscalingPolicyTargetsPoliciesRules")]
    public interface IPsqlDbSystemManagementPolicyAutoscalingPolicyTargetsPoliciesRules
    {
        /// <summary>Docs at Terraform Registry: {@link https://registry.terraform.io/providers/oracle/oci/9.16.0/docs/resources/psql_db_system#adjustment_count PsqlDbSystem#adjustment_count}.</summary>
        [JsiiProperty(name: "adjustmentCount", typeJson: "{\"primitive\":\"number\"}", isOptional: true)]
        [Amazon.JSII.Runtime.Deputy.JsiiOptional]
        double? AdjustmentCount
        {
            get
            {
                return null;
            }
        }

        /// <summary>Docs at Terraform Registry: {@link https://registry.terraform.io/providers/oracle/oci/9.16.0/docs/resources/psql_db_system#cool_down_in_seconds PsqlDbSystem#cool_down_in_seconds}.</summary>
        [JsiiProperty(name: "coolDownInSeconds", typeJson: "{\"primitive\":\"number\"}", isOptional: true)]
        [Amazon.JSII.Runtime.Deputy.JsiiOptional]
        double? CoolDownInSeconds
        {
            get
            {
                return null;
            }
        }

        /// <summary>Docs at Terraform Registry: {@link https://registry.terraform.io/providers/oracle/oci/9.16.0/docs/resources/psql_db_system#direction PsqlDbSystem#direction}.</summary>
        [JsiiProperty(name: "direction", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
        [Amazon.JSII.Runtime.Deputy.JsiiOptional]
        string? Direction
        {
            get
            {
                return null;
            }
        }

        /// <summary>Docs at Terraform Registry: {@link https://registry.terraform.io/providers/oracle/oci/9.16.0/docs/resources/psql_db_system#evaluation_window_in_seconds PsqlDbSystem#evaluation_window_in_seconds}.</summary>
        [JsiiProperty(name: "evaluationWindowInSeconds", typeJson: "{\"primitive\":\"number\"}", isOptional: true)]
        [Amazon.JSII.Runtime.Deputy.JsiiOptional]
        double? EvaluationWindowInSeconds
        {
            get
            {
                return null;
            }
        }

        /// <summary>Docs at Terraform Registry: {@link https://registry.terraform.io/providers/oracle/oci/9.16.0/docs/resources/psql_db_system#operator PsqlDbSystem#operator}.</summary>
        [JsiiProperty(name: "operator", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
        [Amazon.JSII.Runtime.Deputy.JsiiOptional]
        string? Operator
        {
            get
            {
                return null;
            }
        }

        /// <summary>Docs at Terraform Registry: {@link https://registry.terraform.io/providers/oracle/oci/9.16.0/docs/resources/psql_db_system#threshold PsqlDbSystem#threshold}.</summary>
        [JsiiProperty(name: "threshold", typeJson: "{\"primitive\":\"number\"}", isOptional: true)]
        [Amazon.JSII.Runtime.Deputy.JsiiOptional]
        double? Threshold
        {
            get
            {
                return null;
            }
        }

        [JsiiTypeProxy(nativeType: typeof(IPsqlDbSystemManagementPolicyAutoscalingPolicyTargetsPoliciesRules), fullyQualifiedName: "oci.psqlDbSystem.PsqlDbSystemManagementPolicyAutoscalingPolicyTargetsPoliciesRules")]
        internal sealed class _Proxy : DeputyBase, oci.PsqlDbSystem.IPsqlDbSystemManagementPolicyAutoscalingPolicyTargetsPoliciesRules
        {
            private _Proxy(ByRefValue reference): base(reference)
            {
            }

            /// <summary>Docs at Terraform Registry: {@link https://registry.terraform.io/providers/oracle/oci/9.16.0/docs/resources/psql_db_system#adjustment_count PsqlDbSystem#adjustment_count}.</summary>
            [JsiiOptional]
            [JsiiProperty(name: "adjustmentCount", typeJson: "{\"primitive\":\"number\"}", isOptional: true)]
            public double? AdjustmentCount
            {
                get => GetInstanceProperty<double?>();
            }

            /// <summary>Docs at Terraform Registry: {@link https://registry.terraform.io/providers/oracle/oci/9.16.0/docs/resources/psql_db_system#cool_down_in_seconds PsqlDbSystem#cool_down_in_seconds}.</summary>
            [JsiiOptional]
            [JsiiProperty(name: "coolDownInSeconds", typeJson: "{\"primitive\":\"number\"}", isOptional: true)]
            public double? CoolDownInSeconds
            {
                get => GetInstanceProperty<double?>();
            }

            /// <summary>Docs at Terraform Registry: {@link https://registry.terraform.io/providers/oracle/oci/9.16.0/docs/resources/psql_db_system#direction PsqlDbSystem#direction}.</summary>
            [JsiiOptional]
            [JsiiProperty(name: "direction", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
            public string? Direction
            {
                get => GetInstanceProperty<string?>();
            }

            /// <summary>Docs at Terraform Registry: {@link https://registry.terraform.io/providers/oracle/oci/9.16.0/docs/resources/psql_db_system#evaluation_window_in_seconds PsqlDbSystem#evaluation_window_in_seconds}.</summary>
            [JsiiOptional]
            [JsiiProperty(name: "evaluationWindowInSeconds", typeJson: "{\"primitive\":\"number\"}", isOptional: true)]
            public double? EvaluationWindowInSeconds
            {
                get => GetInstanceProperty<double?>();
            }

            /// <summary>Docs at Terraform Registry: {@link https://registry.terraform.io/providers/oracle/oci/9.16.0/docs/resources/psql_db_system#operator PsqlDbSystem#operator}.</summary>
            [JsiiOptional]
            [JsiiProperty(name: "operator", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
            public string? Operator
            {
                get => GetInstanceProperty<string?>();
            }

            /// <summary>Docs at Terraform Registry: {@link https://registry.terraform.io/providers/oracle/oci/9.16.0/docs/resources/psql_db_system#threshold PsqlDbSystem#threshold}.</summary>
            [JsiiOptional]
            [JsiiProperty(name: "threshold", typeJson: "{\"primitive\":\"number\"}", isOptional: true)]
            public double? Threshold
            {
                get => GetInstanceProperty<double?>();
            }
        }
    }
}
