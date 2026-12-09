using Amazon.JSII.Runtime.Deputy;

#pragma warning disable CS0672,CS0809,CS1591

namespace oci.PsqlDbSystem
{
    [JsiiInterface(nativeType: typeof(IPsqlDbSystemManagementPolicyAutoscalingPolicyTargetsCapacity), fullyQualifiedName: "oci.psqlDbSystem.PsqlDbSystemManagementPolicyAutoscalingPolicyTargetsCapacity")]
    public interface IPsqlDbSystemManagementPolicyAutoscalingPolicyTargetsCapacity
    {
        /// <summary>Docs at Terraform Registry: {@link https://registry.terraform.io/providers/oracle/oci/9.16.0/docs/resources/psql_db_system#maximum_count PsqlDbSystem#maximum_count}.</summary>
        [JsiiProperty(name: "maximumCount", typeJson: "{\"primitive\":\"number\"}")]
        double MaximumCount
        {
            get;
        }

        /// <summary>Docs at Terraform Registry: {@link https://registry.terraform.io/providers/oracle/oci/9.16.0/docs/resources/psql_db_system#minimum_count PsqlDbSystem#minimum_count}.</summary>
        [JsiiProperty(name: "minimumCount", typeJson: "{\"primitive\":\"number\"}")]
        double MinimumCount
        {
            get;
        }

        [JsiiTypeProxy(nativeType: typeof(IPsqlDbSystemManagementPolicyAutoscalingPolicyTargetsCapacity), fullyQualifiedName: "oci.psqlDbSystem.PsqlDbSystemManagementPolicyAutoscalingPolicyTargetsCapacity")]
        internal sealed class _Proxy : DeputyBase, oci.PsqlDbSystem.IPsqlDbSystemManagementPolicyAutoscalingPolicyTargetsCapacity
        {
            private _Proxy(ByRefValue reference): base(reference)
            {
            }

            /// <summary>Docs at Terraform Registry: {@link https://registry.terraform.io/providers/oracle/oci/9.16.0/docs/resources/psql_db_system#maximum_count PsqlDbSystem#maximum_count}.</summary>
            [JsiiProperty(name: "maximumCount", typeJson: "{\"primitive\":\"number\"}")]
            public double MaximumCount
            {
                get => GetInstanceProperty<double>()!;
            }

            /// <summary>Docs at Terraform Registry: {@link https://registry.terraform.io/providers/oracle/oci/9.16.0/docs/resources/psql_db_system#minimum_count PsqlDbSystem#minimum_count}.</summary>
            [JsiiProperty(name: "minimumCount", typeJson: "{\"primitive\":\"number\"}")]
            public double MinimumCount
            {
                get => GetInstanceProperty<double>()!;
            }
        }
    }
}
