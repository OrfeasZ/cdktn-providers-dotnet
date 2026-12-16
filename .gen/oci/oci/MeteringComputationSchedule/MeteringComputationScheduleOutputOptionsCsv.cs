using Amazon.JSII.Runtime.Deputy;

#pragma warning disable CS0672,CS0809,CS1591

namespace oci.MeteringComputationSchedule
{
    [JsiiByValue(fqn: "oci.meteringComputationSchedule.MeteringComputationScheduleOutputOptionsCsv")]
    public class MeteringComputationScheduleOutputOptionsCsv : oci.MeteringComputationSchedule.IMeteringComputationScheduleOutputOptionsCsv
    {
        /// <summary>Docs at Terraform Registry: {@link https://registry.terraform.io/providers/oracle/oci/10.0.0/docs/resources/metering_computation_schedule#row_count MeteringComputationSchedule#row_count}.</summary>
        [JsiiOptional]
        [JsiiProperty(name: "rowCount", typeJson: "{\"primitive\":\"number\"}", isOptional: true)]
        public double? RowCount
        {
            get;
            set;
        }

        private object? _shouldSplitFiles;

        /// <summary>Docs at Terraform Registry: {@link https://registry.terraform.io/providers/oracle/oci/10.0.0/docs/resources/metering_computation_schedule#should_split_files MeteringComputationSchedule#should_split_files}.</summary>
        /// <remarks>
        /// <para>Type union: either bool or <see cref="Io.Cdktn.IResolvable" /></para>
        /// </remarks>
        [JsiiOptional]
        [JsiiProperty(name: "shouldSplitFiles", typeJson: "{\"union\":{\"types\":[{\"primitive\":\"boolean\"},{\"fqn\":\"cdktn.IResolvable\"}]}}", isOptional: true)]
        public object? ShouldSplitFiles
        {
            get => _shouldSplitFiles;
            set
            {
                if (Amazon.JSII.Runtime.Configuration.RuntimeTypeChecking)
                {
                    switch (value)
                    {
                        case bool cast_cd4240:
                            break;
                        case Io.Cdktn.IResolvable cast_cd4240:
                            break;
                        case Amazon.JSII.Runtime.Deputy.AnonymousObject cast_cd4240:
                            // Not enough information to type-check...
                            break;
                        case null:
                            break;
                        default:
                            throw new System.ArgumentException($"Expected {nameof(value)} to be one of: bool, {typeof(Io.Cdktn.IResolvable).FullName}; received {value.GetType().FullName}", nameof(value));
                    }
                }
                _shouldSplitFiles = value;
            }
        }
    }
}
