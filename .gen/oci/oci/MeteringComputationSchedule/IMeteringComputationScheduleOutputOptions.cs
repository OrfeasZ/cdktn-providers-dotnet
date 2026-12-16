using Amazon.JSII.Runtime.Deputy;

#pragma warning disable CS0672,CS0809,CS1591

namespace oci.MeteringComputationSchedule
{
    [JsiiInterface(nativeType: typeof(IMeteringComputationScheduleOutputOptions), fullyQualifiedName: "oci.meteringComputationSchedule.MeteringComputationScheduleOutputOptions")]
    public interface IMeteringComputationScheduleOutputOptions
    {
        /// <summary>csv block.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/oracle/oci/10.0.0/docs/resources/metering_computation_schedule#csv MeteringComputationSchedule#csv}
        /// </remarks>
        [JsiiProperty(name: "csv", typeJson: "{\"fqn\":\"oci.meteringComputationSchedule.MeteringComputationScheduleOutputOptionsCsv\"}", isOptional: true)]
        [Amazon.JSII.Runtime.Deputy.JsiiOptional]
        oci.MeteringComputationSchedule.IMeteringComputationScheduleOutputOptionsCsv? Csv
        {
            get
            {
                return null;
            }
        }

        [JsiiTypeProxy(nativeType: typeof(IMeteringComputationScheduleOutputOptions), fullyQualifiedName: "oci.meteringComputationSchedule.MeteringComputationScheduleOutputOptions")]
        internal sealed class _Proxy : DeputyBase, oci.MeteringComputationSchedule.IMeteringComputationScheduleOutputOptions
        {
            private _Proxy(ByRefValue reference): base(reference)
            {
            }

            /// <summary>csv block.</summary>
            /// <remarks>
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/oracle/oci/10.0.0/docs/resources/metering_computation_schedule#csv MeteringComputationSchedule#csv}
            /// </remarks>
            [JsiiOptional]
            [JsiiProperty(name: "csv", typeJson: "{\"fqn\":\"oci.meteringComputationSchedule.MeteringComputationScheduleOutputOptionsCsv\"}", isOptional: true)]
            public oci.MeteringComputationSchedule.IMeteringComputationScheduleOutputOptionsCsv? Csv
            {
                get => GetInstanceProperty<oci.MeteringComputationSchedule.IMeteringComputationScheduleOutputOptionsCsv?>();
            }
        }
    }
}
