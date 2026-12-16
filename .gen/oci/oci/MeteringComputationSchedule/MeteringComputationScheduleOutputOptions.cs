using Amazon.JSII.Runtime.Deputy;

#pragma warning disable CS0672,CS0809,CS1591

namespace oci.MeteringComputationSchedule
{
    [JsiiByValue(fqn: "oci.meteringComputationSchedule.MeteringComputationScheduleOutputOptions")]
    public class MeteringComputationScheduleOutputOptions : oci.MeteringComputationSchedule.IMeteringComputationScheduleOutputOptions
    {
        /// <summary>csv block.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/oracle/oci/10.0.0/docs/resources/metering_computation_schedule#csv MeteringComputationSchedule#csv}
        /// </remarks>
        [JsiiOptional]
        [JsiiProperty(name: "csv", typeJson: "{\"fqn\":\"oci.meteringComputationSchedule.MeteringComputationScheduleOutputOptionsCsv\"}", isOptional: true)]
        public oci.MeteringComputationSchedule.IMeteringComputationScheduleOutputOptionsCsv? Csv
        {
            get;
            set;
        }
    }
}
