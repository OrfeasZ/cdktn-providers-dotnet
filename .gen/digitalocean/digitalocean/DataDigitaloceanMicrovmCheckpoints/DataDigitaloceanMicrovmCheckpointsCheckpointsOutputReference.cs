using Amazon.JSII.Runtime.Deputy;

#pragma warning disable CS0672,CS0809,CS1591

namespace digitalocean.DataDigitaloceanMicrovmCheckpoints
{
    [JsiiClass(nativeType: typeof(digitalocean.DataDigitaloceanMicrovmCheckpoints.DataDigitaloceanMicrovmCheckpointsCheckpointsOutputReference), fullyQualifiedName: "digitalocean.dataDigitaloceanMicrovmCheckpoints.DataDigitaloceanMicrovmCheckpointsCheckpointsOutputReference", parametersJson: "[{\"docs\":{\"summary\":\"The parent resource.\"},\"name\":\"terraformResource\",\"type\":{\"fqn\":\"cdktn.IInterpolatingParent\"}},{\"docs\":{\"summary\":\"The attribute on the parent resource this class is referencing.\"},\"name\":\"terraformAttribute\",\"type\":{\"primitive\":\"string\"}},{\"docs\":{\"summary\":\"the index of this item in the list.\"},\"name\":\"complexObjectIndex\",\"type\":{\"primitive\":\"number\"}},{\"docs\":{\"summary\":\"whether the list is wrapping a set (will add tolist() to be able to access an item via an index).\"},\"name\":\"complexObjectIsFromSet\",\"type\":{\"primitive\":\"boolean\"}}]")]
    public class DataDigitaloceanMicrovmCheckpointsCheckpointsOutputReference : Io.Cdktn.ComplexObject
    {
        /// <param name="terraformResource">The parent resource.</param>
        /// <param name="terraformAttribute">The attribute on the parent resource this class is referencing.</param>
        /// <param name="complexObjectIndex">the index of this item in the list.</param>
        /// <param name="complexObjectIsFromSet">whether the list is wrapping a set (will add tolist() to be able to access an item via an index).</param>
        public DataDigitaloceanMicrovmCheckpointsCheckpointsOutputReference(Io.Cdktn.IInterpolatingParent terraformResource, string terraformAttribute, double complexObjectIndex, bool complexObjectIsFromSet): base(_MakeDeputyProps(terraformResource, terraformAttribute, complexObjectIndex, complexObjectIsFromSet))
        {
        }

        [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
        private static DeputyProps _MakeDeputyProps(Io.Cdktn.IInterpolatingParent terraformResource, string terraformAttribute, double complexObjectIndex, bool complexObjectIsFromSet)
        {
            return new DeputyProps(new object?[]{terraformResource, terraformAttribute, complexObjectIndex, complexObjectIsFromSet});
        }

        /// <summary>Used by jsii to construct an instance of this class from a Javascript-owned object reference</summary>
        /// <param name="reference">The Javascript-owned object reference</param>
        [System.ComponentModel.EditorBrowsable(System.ComponentModel.EditorBrowsableState.Never)]
        protected DataDigitaloceanMicrovmCheckpointsCheckpointsOutputReference(ByRefValue reference): base(reference)
        {
        }

        /// <summary>Used by jsii to construct an instance of this class from DeputyProps</summary>
        /// <param name="props">The deputy props</param>
        [System.ComponentModel.EditorBrowsable(System.ComponentModel.EditorBrowsableState.Never)]
        protected DataDigitaloceanMicrovmCheckpointsCheckpointsOutputReference(DeputyProps props): base(props)
        {
        }

        [JsiiProperty(name: "createdAt", typeJson: "{\"primitive\":\"string\"}")]
        public virtual string CreatedAt
        {
            get => GetInstanceProperty<string>()!;
        }

        [JsiiProperty(name: "diskBytes", typeJson: "{\"primitive\":\"number\"}")]
        public virtual double DiskBytes
        {
            get => GetInstanceProperty<double>()!;
        }

        [JsiiProperty(name: "failureReason", typeJson: "{\"primitive\":\"string\"}")]
        public virtual string FailureReason
        {
            get => GetInstanceProperty<string>()!;
        }

        [JsiiProperty(name: "id", typeJson: "{\"primitive\":\"string\"}")]
        public virtual string Id
        {
            get => GetInstanceProperty<string>()!;
        }

        [JsiiProperty(name: "memoryBytes", typeJson: "{\"primitive\":\"number\"}")]
        public virtual double MemoryBytes
        {
            get => GetInstanceProperty<double>()!;
        }

        [JsiiProperty(name: "microvmId", typeJson: "{\"primitive\":\"string\"}")]
        public virtual string MicrovmId
        {
            get => GetInstanceProperty<string>()!;
        }

        [JsiiProperty(name: "microvmName", typeJson: "{\"primitive\":\"string\"}")]
        public virtual string MicrovmName
        {
            get => GetInstanceProperty<string>()!;
        }

        [JsiiProperty(name: "name", typeJson: "{\"primitive\":\"string\"}")]
        public virtual string Name
        {
            get => GetInstanceProperty<string>()!;
        }

        [JsiiProperty(name: "ociRef", typeJson: "{\"primitive\":\"string\"}")]
        public virtual string OciRef
        {
            get => GetInstanceProperty<string>()!;
        }

        [JsiiProperty(name: "region", typeJson: "{\"primitive\":\"string\"}")]
        public virtual string Region
        {
            get => GetInstanceProperty<string>()!;
        }

        [JsiiProperty(name: "size", typeJson: "{\"fqn\":\"digitalocean.dataDigitaloceanMicrovmCheckpoints.DataDigitaloceanMicrovmCheckpointsCheckpointsSizeList\"}")]
        public virtual digitalocean.DataDigitaloceanMicrovmCheckpoints.DataDigitaloceanMicrovmCheckpointsCheckpointsSizeList Size
        {
            get => GetInstanceProperty<digitalocean.DataDigitaloceanMicrovmCheckpoints.DataDigitaloceanMicrovmCheckpointsCheckpointsSizeList>()!;
        }

        [JsiiProperty(name: "status", typeJson: "{\"primitive\":\"string\"}")]
        public virtual string Status
        {
            get => GetInstanceProperty<string>()!;
        }

        [JsiiOptional]
        [JsiiProperty(name: "internalValue", typeJson: "{\"fqn\":\"digitalocean.dataDigitaloceanMicrovmCheckpoints.DataDigitaloceanMicrovmCheckpointsCheckpoints\"}", isOptional: true)]
        public virtual digitalocean.DataDigitaloceanMicrovmCheckpoints.IDataDigitaloceanMicrovmCheckpointsCheckpoints? InternalValue
        {
            get => GetInstanceProperty<digitalocean.DataDigitaloceanMicrovmCheckpoints.IDataDigitaloceanMicrovmCheckpointsCheckpoints?>();
            set => SetInstanceProperty(value);
        }
    }
}
