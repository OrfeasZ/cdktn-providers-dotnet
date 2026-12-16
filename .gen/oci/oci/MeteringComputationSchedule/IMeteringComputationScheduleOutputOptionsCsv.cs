using Amazon.JSII.Runtime.Deputy;

#pragma warning disable CS0672,CS0809,CS1591

namespace oci.MeteringComputationSchedule
{
    [JsiiInterface(nativeType: typeof(IMeteringComputationScheduleOutputOptionsCsv), fullyQualifiedName: "oci.meteringComputationSchedule.MeteringComputationScheduleOutputOptionsCsv")]
    public interface IMeteringComputationScheduleOutputOptionsCsv
    {
        /// <summary>Docs at Terraform Registry: {@link https://registry.terraform.io/providers/oracle/oci/10.0.0/docs/resources/metering_computation_schedule#row_count MeteringComputationSchedule#row_count}.</summary>
        [JsiiProperty(name: "rowCount", typeJson: "{\"primitive\":\"number\"}", isOptional: true)]
        [Amazon.JSII.Runtime.Deputy.JsiiOptional]
        double? RowCount
        {
            get
            {
                return null;
            }
        }

        /// <summary>Docs at Terraform Registry: {@link https://registry.terraform.io/providers/oracle/oci/10.0.0/docs/resources/metering_computation_schedule#should_split_files MeteringComputationSchedule#should_split_files}.</summary>
        /// <remarks>
        /// <para>Type union: either bool or <see cref="Io.Cdktn.IResolvable" /></para>
        /// </remarks>
        [JsiiProperty(name: "shouldSplitFiles", typeJson: "{\"union\":{\"types\":[{\"primitive\":\"boolean\"},{\"fqn\":\"cdktn.IResolvable\"}]}}", isOptional: true)]
        [Amazon.JSII.Runtime.Deputy.JsiiOptional]
        object? ShouldSplitFiles
        {
            get
            {
                return null;
            }
        }

        [JsiiTypeProxy(nativeType: typeof(IMeteringComputationScheduleOutputOptionsCsv), fullyQualifiedName: "oci.meteringComputationSchedule.MeteringComputationScheduleOutputOptionsCsv")]
        internal sealed class _Proxy : DeputyBase, oci.MeteringComputationSchedule.IMeteringComputationScheduleOutputOptionsCsv
        {
            private _Proxy(ByRefValue reference): base(reference)
            {
            }

            /// <summary>Docs at Terraform Registry: {@link https://registry.terraform.io/providers/oracle/oci/10.0.0/docs/resources/metering_computation_schedule#row_count MeteringComputationSchedule#row_count}.</summary>
            [JsiiOptional]
            [JsiiProperty(name: "rowCount", typeJson: "{\"primitive\":\"number\"}", isOptional: true)]
            public double? RowCount
            {
                get => GetInstanceProperty<double?>();
            }

            /// <summary>Docs at Terraform Registry: {@link https://registry.terraform.io/providers/oracle/oci/10.0.0/docs/resources/metering_computation_schedule#should_split_files MeteringComputationSchedule#should_split_files}.</summary>
            /// <remarks>
            /// <para>Type union: either bool or <see cref="Io.Cdktn.IResolvable" /></para>
            /// </remarks>
            [JsiiOptional]
            [JsiiProperty(name: "shouldSplitFiles", typeJson: "{\"union\":{\"types\":[{\"primitive\":\"boolean\"},{\"fqn\":\"cdktn.IResolvable\"}]}}", isOptional: true)]
            public object? ShouldSplitFiles
            {
                get => GetInstanceProperty<object?>();
            }
        }
    }
}
