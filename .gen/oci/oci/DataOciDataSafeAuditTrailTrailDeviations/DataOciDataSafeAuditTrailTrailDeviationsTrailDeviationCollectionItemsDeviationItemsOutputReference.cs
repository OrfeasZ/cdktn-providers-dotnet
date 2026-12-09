using Amazon.JSII.Runtime.Deputy;

#pragma warning disable CS0672,CS0809,CS1591

namespace oci.DataOciDataSafeAuditTrailTrailDeviations
{
    [JsiiClass(nativeType: typeof(oci.DataOciDataSafeAuditTrailTrailDeviations.DataOciDataSafeAuditTrailTrailDeviationsTrailDeviationCollectionItemsDeviationItemsOutputReference), fullyQualifiedName: "oci.dataOciDataSafeAuditTrailTrailDeviations.DataOciDataSafeAuditTrailTrailDeviationsTrailDeviationCollectionItemsDeviationItemsOutputReference", parametersJson: "[{\"docs\":{\"summary\":\"The parent resource.\"},\"name\":\"terraformResource\",\"type\":{\"fqn\":\"cdktn.IInterpolatingParent\"}},{\"docs\":{\"summary\":\"The attribute on the parent resource this class is referencing.\"},\"name\":\"terraformAttribute\",\"type\":{\"primitive\":\"string\"}},{\"docs\":{\"summary\":\"the index of this item in the list.\"},\"name\":\"complexObjectIndex\",\"type\":{\"primitive\":\"number\"}},{\"docs\":{\"summary\":\"whether the list is wrapping a set (will add tolist() to be able to access an item via an index).\"},\"name\":\"complexObjectIsFromSet\",\"type\":{\"primitive\":\"boolean\"}}]")]
    public class DataOciDataSafeAuditTrailTrailDeviationsTrailDeviationCollectionItemsDeviationItemsOutputReference : Io.Cdktn.ComplexObject
    {
        /// <param name="terraformResource">The parent resource.</param>
        /// <param name="terraformAttribute">The attribute on the parent resource this class is referencing.</param>
        /// <param name="complexObjectIndex">the index of this item in the list.</param>
        /// <param name="complexObjectIsFromSet">whether the list is wrapping a set (will add tolist() to be able to access an item via an index).</param>
        public DataOciDataSafeAuditTrailTrailDeviationsTrailDeviationCollectionItemsDeviationItemsOutputReference(Io.Cdktn.IInterpolatingParent terraformResource, string terraformAttribute, double complexObjectIndex, bool complexObjectIsFromSet): base(_MakeDeputyProps(terraformResource, terraformAttribute, complexObjectIndex, complexObjectIsFromSet))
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
        protected DataOciDataSafeAuditTrailTrailDeviationsTrailDeviationCollectionItemsDeviationItemsOutputReference(ByRefValue reference): base(reference)
        {
        }

        /// <summary>Used by jsii to construct an instance of this class from DeputyProps</summary>
        /// <param name="props">The deputy props</param>
        [System.ComponentModel.EditorBrowsable(System.ComponentModel.EditorBrowsableState.Never)]
        protected DataOciDataSafeAuditTrailTrailDeviationsTrailDeviationCollectionItemsDeviationItemsOutputReference(DeputyProps props): base(props)
        {
        }

        [JsiiProperty(name: "auditCollectionStartTime", typeJson: "{\"primitive\":\"string\"}")]
        public virtual string AuditCollectionStartTime
        {
            get => GetInstanceProperty<string>()!;
        }

        [JsiiProperty(name: "auditCollectionStartTimeSources", typeJson: "{\"collection\":{\"elementtype\":{\"primitive\":\"string\"},\"kind\":\"array\"}}")]
        public virtual string[] AuditCollectionStartTimeSources
        {
            get => GetInstanceProperty<string[]>()!;
        }

        [JsiiProperty(name: "autoPurgeSources", typeJson: "{\"collection\":{\"elementtype\":{\"primitive\":\"string\"},\"kind\":\"array\"}}")]
        public virtual string[] AutoPurgeSources
        {
            get => GetInstanceProperty<string[]>()!;
        }

        [JsiiProperty(name: "canUpdateLastArchiveTimeOnTarget", typeJson: "{\"fqn\":\"cdktn.IResolvable\"}")]
        public virtual Io.Cdktn.IResolvable CanUpdateLastArchiveTimeOnTarget
        {
            get => GetInstanceProperty<Io.Cdktn.IResolvable>()!;
        }

        [JsiiProperty(name: "deviationDetails", typeJson: "{\"primitive\":\"string\"}")]
        public virtual string DeviationDetails
        {
            get => GetInstanceProperty<string>()!;
        }

        [JsiiProperty(name: "deviationType", typeJson: "{\"primitive\":\"string\"}")]
        public virtual string DeviationType
        {
            get => GetInstanceProperty<string>()!;
        }

        [JsiiProperty(name: "isAutoPurgeEnabled", typeJson: "{\"fqn\":\"cdktn.IResolvable\"}")]
        public virtual Io.Cdktn.IResolvable IsAutoPurgeEnabled
        {
            get => GetInstanceProperty<Io.Cdktn.IResolvable>()!;
        }

        [JsiiProperty(name: "status", typeJson: "{\"primitive\":\"string\"}")]
        public virtual string Status
        {
            get => GetInstanceProperty<string>()!;
        }

        [JsiiProperty(name: "statusSources", typeJson: "{\"collection\":{\"elementtype\":{\"primitive\":\"string\"},\"kind\":\"array\"}}")]
        public virtual string[] StatusSources
        {
            get => GetInstanceProperty<string[]>()!;
        }

        [JsiiProperty(name: "updateLastArchiveTimeSources", typeJson: "{\"collection\":{\"elementtype\":{\"primitive\":\"string\"},\"kind\":\"array\"}}")]
        public virtual string[] UpdateLastArchiveTimeSources
        {
            get => GetInstanceProperty<string[]>()!;
        }

        [JsiiOptional]
        [JsiiProperty(name: "internalValue", typeJson: "{\"fqn\":\"oci.dataOciDataSafeAuditTrailTrailDeviations.DataOciDataSafeAuditTrailTrailDeviationsTrailDeviationCollectionItemsDeviationItems\"}", isOptional: true)]
        public virtual oci.DataOciDataSafeAuditTrailTrailDeviations.IDataOciDataSafeAuditTrailTrailDeviationsTrailDeviationCollectionItemsDeviationItems? InternalValue
        {
            get => GetInstanceProperty<oci.DataOciDataSafeAuditTrailTrailDeviations.IDataOciDataSafeAuditTrailTrailDeviationsTrailDeviationCollectionItemsDeviationItems?>();
            set => SetInstanceProperty(value);
        }
    }
}
