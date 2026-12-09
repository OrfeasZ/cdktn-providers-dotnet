using Amazon.JSII.Runtime.Deputy;

#pragma warning disable CS0672,CS0809,CS1591

namespace oci.PsqlDbSystem
{
    #pragma warning disable CS8618

    [JsiiByValue(fqn: "oci.psqlDbSystem.PsqlDbSystemManagementPolicyAutoscalingPolicyTargetsCapacity")]
    public class PsqlDbSystemManagementPolicyAutoscalingPolicyTargetsCapacity : oci.PsqlDbSystem.IPsqlDbSystemManagementPolicyAutoscalingPolicyTargetsCapacity
    {
        /// <summary>Docs at Terraform Registry: {@link https://registry.terraform.io/providers/oracle/oci/9.16.0/docs/resources/psql_db_system#maximum_count PsqlDbSystem#maximum_count}.</summary>
        [JsiiProperty(name: "maximumCount", typeJson: "{\"primitive\":\"number\"}")]
        public double MaximumCount
        {
            get;
            set;
        }

        /// <summary>Docs at Terraform Registry: {@link https://registry.terraform.io/providers/oracle/oci/9.16.0/docs/resources/psql_db_system#minimum_count PsqlDbSystem#minimum_count}.</summary>
        [JsiiProperty(name: "minimumCount", typeJson: "{\"primitive\":\"number\"}")]
        public double MinimumCount
        {
            get;
            set;
        }
    }
}
