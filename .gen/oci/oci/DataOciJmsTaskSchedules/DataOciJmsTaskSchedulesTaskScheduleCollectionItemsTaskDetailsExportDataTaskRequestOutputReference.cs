using Amazon.JSII.Runtime.Deputy;

#pragma warning disable CS0672,CS0809,CS1591

namespace oci.DataOciJmsTaskSchedules
{
    [JsiiClass(nativeType: typeof(oci.DataOciJmsTaskSchedules.DataOciJmsTaskSchedulesTaskScheduleCollectionItemsTaskDetailsExportDataTaskRequestOutputReference), fullyQualifiedName: "oci.dataOciJmsTaskSchedules.DataOciJmsTaskSchedulesTaskScheduleCollectionItemsTaskDetailsExportDataTaskRequestOutputReference", parametersJson: "[{\"docs\":{\"summary\":\"The parent resource.\"},\"name\":\"terraformResource\",\"type\":{\"fqn\":\"cdktn.IInterpolatingParent\"}},{\"docs\":{\"summary\":\"The attribute on the parent resource this class is referencing.\"},\"name\":\"terraformAttribute\",\"type\":{\"primitive\":\"string\"}},{\"docs\":{\"summary\":\"the index of this item in the list.\"},\"name\":\"complexObjectIndex\",\"type\":{\"primitive\":\"number\"}},{\"docs\":{\"summary\":\"whether the list is wrapping a set (will add tolist() to be able to access an item via an index).\"},\"name\":\"complexObjectIsFromSet\",\"type\":{\"primitive\":\"boolean\"}}]")]
    public class DataOciJmsTaskSchedulesTaskScheduleCollectionItemsTaskDetailsExportDataTaskRequestOutputReference : Io.Cdktn.ComplexObject
    {
        /// <param name="terraformResource">The parent resource.</param>
        /// <param name="terraformAttribute">The attribute on the parent resource this class is referencing.</param>
        /// <param name="complexObjectIndex">the index of this item in the list.</param>
        /// <param name="complexObjectIsFromSet">whether the list is wrapping a set (will add tolist() to be able to access an item via an index).</param>
        public DataOciJmsTaskSchedulesTaskScheduleCollectionItemsTaskDetailsExportDataTaskRequestOutputReference(Io.Cdktn.IInterpolatingParent terraformResource, string terraformAttribute, double complexObjectIndex, bool complexObjectIsFromSet): base(_MakeDeputyProps(terraformResource, terraformAttribute, complexObjectIndex, complexObjectIsFromSet))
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
        protected DataOciJmsTaskSchedulesTaskScheduleCollectionItemsTaskDetailsExportDataTaskRequestOutputReference(ByRefValue reference): base(reference)
        {
        }

        /// <summary>Used by jsii to construct an instance of this class from DeputyProps</summary>
        /// <param name="props">The deputy props</param>
        [System.ComponentModel.EditorBrowsable(System.ComponentModel.EditorBrowsableState.Never)]
        protected DataOciJmsTaskSchedulesTaskScheduleCollectionItemsTaskDetailsExportDataTaskRequestOutputReference(DeputyProps props): base(props)
        {
        }

        [JsiiProperty(name: "displayName", typeJson: "{\"primitive\":\"string\"}")]
        public virtual string DisplayName
        {
            get => GetInstanceProperty<string>()!;
        }

        [JsiiProperty(name: "exportDataFilters", typeJson: "{\"fqn\":\"oci.dataOciJmsTaskSchedules.DataOciJmsTaskSchedulesTaskScheduleCollectionItemsTaskDetailsExportDataTaskRequestExportDataFiltersList\"}")]
        public virtual oci.DataOciJmsTaskSchedules.DataOciJmsTaskSchedulesTaskScheduleCollectionItemsTaskDetailsExportDataTaskRequestExportDataFiltersList ExportDataFilters
        {
            get => GetInstanceProperty<oci.DataOciJmsTaskSchedules.DataOciJmsTaskSchedulesTaskScheduleCollectionItemsTaskDetailsExportDataTaskRequestExportDataFiltersList>()!;
        }

        [JsiiProperty(name: "exportDuration", typeJson: "{\"primitive\":\"string\"}")]
        public virtual string ExportDuration
        {
            get => GetInstanceProperty<string>()!;
        }

        [JsiiProperty(name: "exportResources", typeJson: "{\"primitive\":\"string\"}")]
        public virtual string ExportResources
        {
            get => GetInstanceProperty<string>()!;
        }

        [JsiiProperty(name: "isCrossRegionAcknowledged", typeJson: "{\"fqn\":\"cdktn.IResolvable\"}")]
        public virtual Io.Cdktn.IResolvable IsCrossRegionAcknowledged
        {
            get => GetInstanceProperty<Io.Cdktn.IResolvable>()!;
        }

        [JsiiProperty(name: "targetBucketName", typeJson: "{\"primitive\":\"string\"}")]
        public virtual string TargetBucketName
        {
            get => GetInstanceProperty<string>()!;
        }

        [JsiiProperty(name: "targetBucketNamespace", typeJson: "{\"primitive\":\"string\"}")]
        public virtual string TargetBucketNamespace
        {
            get => GetInstanceProperty<string>()!;
        }

        [JsiiProperty(name: "targetBucketRegion", typeJson: "{\"primitive\":\"string\"}")]
        public virtual string TargetBucketRegion
        {
            get => GetInstanceProperty<string>()!;
        }

        [JsiiOptional]
        [JsiiProperty(name: "internalValue", typeJson: "{\"fqn\":\"oci.dataOciJmsTaskSchedules.DataOciJmsTaskSchedulesTaskScheduleCollectionItemsTaskDetailsExportDataTaskRequest\"}", isOptional: true)]
        public virtual oci.DataOciJmsTaskSchedules.IDataOciJmsTaskSchedulesTaskScheduleCollectionItemsTaskDetailsExportDataTaskRequest? InternalValue
        {
            get => GetInstanceProperty<oci.DataOciJmsTaskSchedules.IDataOciJmsTaskSchedulesTaskScheduleCollectionItemsTaskDetailsExportDataTaskRequest?>();
            set => SetInstanceProperty(value);
        }
    }
}
