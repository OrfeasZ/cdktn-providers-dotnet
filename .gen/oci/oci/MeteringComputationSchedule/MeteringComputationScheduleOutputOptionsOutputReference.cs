using Amazon.JSII.Runtime.Deputy;

#pragma warning disable CS0672,CS0809,CS1591

namespace oci.MeteringComputationSchedule
{
    [JsiiClass(nativeType: typeof(oci.MeteringComputationSchedule.MeteringComputationScheduleOutputOptionsOutputReference), fullyQualifiedName: "oci.meteringComputationSchedule.MeteringComputationScheduleOutputOptionsOutputReference", parametersJson: "[{\"docs\":{\"summary\":\"The parent resource.\"},\"name\":\"terraformResource\",\"type\":{\"fqn\":\"cdktn.IInterpolatingParent\"}},{\"docs\":{\"summary\":\"The attribute on the parent resource this class is referencing.\"},\"name\":\"terraformAttribute\",\"type\":{\"primitive\":\"string\"}}]")]
    public class MeteringComputationScheduleOutputOptionsOutputReference : Io.Cdktn.ComplexObject
    {
        /// <param name="terraformResource">The parent resource.</param>
        /// <param name="terraformAttribute">The attribute on the parent resource this class is referencing.</param>
        public MeteringComputationScheduleOutputOptionsOutputReference(Io.Cdktn.IInterpolatingParent terraformResource, string terraformAttribute): base(_MakeDeputyProps(terraformResource, terraformAttribute))
        {
        }

        [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
        private static DeputyProps _MakeDeputyProps(Io.Cdktn.IInterpolatingParent terraformResource, string terraformAttribute)
        {
            return new DeputyProps(new object?[]{terraformResource, terraformAttribute});
        }

        /// <summary>Used by jsii to construct an instance of this class from a Javascript-owned object reference</summary>
        /// <param name="reference">The Javascript-owned object reference</param>
        [System.ComponentModel.EditorBrowsable(System.ComponentModel.EditorBrowsableState.Never)]
        protected MeteringComputationScheduleOutputOptionsOutputReference(ByRefValue reference): base(reference)
        {
        }

        /// <summary>Used by jsii to construct an instance of this class from DeputyProps</summary>
        /// <param name="props">The deputy props</param>
        [System.ComponentModel.EditorBrowsable(System.ComponentModel.EditorBrowsableState.Never)]
        protected MeteringComputationScheduleOutputOptionsOutputReference(DeputyProps props): base(props)
        {
        }

        [JsiiMethod(name: "putCsv", parametersJson: "[{\"name\":\"value\",\"type\":{\"fqn\":\"oci.meteringComputationSchedule.MeteringComputationScheduleOutputOptionsCsv\"}}]")]
        public virtual void PutCsv(oci.MeteringComputationSchedule.IMeteringComputationScheduleOutputOptionsCsv @value)
        {
            InvokeInstanceVoidMethod(new System.Type[]{typeof(oci.MeteringComputationSchedule.IMeteringComputationScheduleOutputOptionsCsv)}, new object[]{@value});
        }

        [JsiiMethod(name: "resetCsv")]
        public virtual void ResetCsv()
        {
            InvokeInstanceVoidMethod(new System.Type[]{}, new object[]{});
        }

        [JsiiProperty(name: "csv", typeJson: "{\"fqn\":\"oci.meteringComputationSchedule.MeteringComputationScheduleOutputOptionsCsvOutputReference\"}")]
        public virtual oci.MeteringComputationSchedule.MeteringComputationScheduleOutputOptionsCsvOutputReference Csv
        {
            get => GetInstanceProperty<oci.MeteringComputationSchedule.MeteringComputationScheduleOutputOptionsCsvOutputReference>()!;
        }

        [JsiiOptional]
        [JsiiProperty(name: "csvInput", typeJson: "{\"fqn\":\"oci.meteringComputationSchedule.MeteringComputationScheduleOutputOptionsCsv\"}", isOptional: true)]
        public virtual oci.MeteringComputationSchedule.IMeteringComputationScheduleOutputOptionsCsv? CsvInput
        {
            get => GetInstanceProperty<oci.MeteringComputationSchedule.IMeteringComputationScheduleOutputOptionsCsv?>();
        }

        [JsiiOptional]
        [JsiiProperty(name: "internalValue", typeJson: "{\"fqn\":\"oci.meteringComputationSchedule.MeteringComputationScheduleOutputOptions\"}", isOptional: true)]
        public virtual oci.MeteringComputationSchedule.IMeteringComputationScheduleOutputOptions? InternalValue
        {
            get => GetInstanceProperty<oci.MeteringComputationSchedule.IMeteringComputationScheduleOutputOptions?>();
            set => SetInstanceProperty(value);
        }
    }
}
