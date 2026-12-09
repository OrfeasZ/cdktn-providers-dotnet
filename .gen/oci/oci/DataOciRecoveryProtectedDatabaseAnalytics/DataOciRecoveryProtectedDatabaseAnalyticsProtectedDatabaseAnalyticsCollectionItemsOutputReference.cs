using Amazon.JSII.Runtime.Deputy;

#pragma warning disable CS0672,CS0809,CS1591

namespace oci.DataOciRecoveryProtectedDatabaseAnalytics
{
    [JsiiClass(nativeType: typeof(oci.DataOciRecoveryProtectedDatabaseAnalytics.DataOciRecoveryProtectedDatabaseAnalyticsProtectedDatabaseAnalyticsCollectionItemsOutputReference), fullyQualifiedName: "oci.dataOciRecoveryProtectedDatabaseAnalytics.DataOciRecoveryProtectedDatabaseAnalyticsProtectedDatabaseAnalyticsCollectionItemsOutputReference", parametersJson: "[{\"docs\":{\"summary\":\"The parent resource.\"},\"name\":\"terraformResource\",\"type\":{\"fqn\":\"cdktn.IInterpolatingParent\"}},{\"docs\":{\"summary\":\"The attribute on the parent resource this class is referencing.\"},\"name\":\"terraformAttribute\",\"type\":{\"primitive\":\"string\"}},{\"docs\":{\"summary\":\"the index of this item in the list.\"},\"name\":\"complexObjectIndex\",\"type\":{\"primitive\":\"number\"}},{\"docs\":{\"summary\":\"whether the list is wrapping a set (will add tolist() to be able to access an item via an index).\"},\"name\":\"complexObjectIsFromSet\",\"type\":{\"primitive\":\"boolean\"}}]")]
    public class DataOciRecoveryProtectedDatabaseAnalyticsProtectedDatabaseAnalyticsCollectionItemsOutputReference : Io.Cdktn.ComplexObject
    {
        /// <param name="terraformResource">The parent resource.</param>
        /// <param name="terraformAttribute">The attribute on the parent resource this class is referencing.</param>
        /// <param name="complexObjectIndex">the index of this item in the list.</param>
        /// <param name="complexObjectIsFromSet">whether the list is wrapping a set (will add tolist() to be able to access an item via an index).</param>
        public DataOciRecoveryProtectedDatabaseAnalyticsProtectedDatabaseAnalyticsCollectionItemsOutputReference(Io.Cdktn.IInterpolatingParent terraformResource, string terraformAttribute, double complexObjectIndex, bool complexObjectIsFromSet): base(_MakeDeputyProps(terraformResource, terraformAttribute, complexObjectIndex, complexObjectIsFromSet))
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
        protected DataOciRecoveryProtectedDatabaseAnalyticsProtectedDatabaseAnalyticsCollectionItemsOutputReference(ByRefValue reference): base(reference)
        {
        }

        /// <summary>Used by jsii to construct an instance of this class from DeputyProps</summary>
        /// <param name="props">The deputy props</param>
        [System.ComponentModel.EditorBrowsable(System.ComponentModel.EditorBrowsableState.Never)]
        protected DataOciRecoveryProtectedDatabaseAnalyticsProtectedDatabaseAnalyticsCollectionItemsOutputReference(DeputyProps props): base(props)
        {
        }

        [JsiiProperty(name: "dimensions", typeJson: "{\"fqn\":\"cdktn.StringMap\"}")]
        public virtual Io.Cdktn.StringMap Dimensions
        {
            get => GetInstanceProperty<Io.Cdktn.StringMap>()!;
        }

        [JsiiProperty(name: "metadata", typeJson: "{\"fqn\":\"oci.dataOciRecoveryProtectedDatabaseAnalytics.DataOciRecoveryProtectedDatabaseAnalyticsProtectedDatabaseAnalyticsCollectionItemsMetadataList\"}")]
        public virtual oci.DataOciRecoveryProtectedDatabaseAnalytics.DataOciRecoveryProtectedDatabaseAnalyticsProtectedDatabaseAnalyticsCollectionItemsMetadataList Metadata
        {
            get => GetInstanceProperty<oci.DataOciRecoveryProtectedDatabaseAnalytics.DataOciRecoveryProtectedDatabaseAnalyticsProtectedDatabaseAnalyticsCollectionItemsMetadataList>()!;
        }

        [JsiiProperty(name: "metricName", typeJson: "{\"primitive\":\"string\"}")]
        public virtual string MetricName
        {
            get => GetInstanceProperty<string>()!;
        }

        [JsiiProperty(name: "value", typeJson: "{\"primitive\":\"number\"}")]
        public virtual double Value
        {
            get => GetInstanceProperty<double>()!;
        }

        [JsiiOptional]
        [JsiiProperty(name: "internalValue", typeJson: "{\"fqn\":\"oci.dataOciRecoveryProtectedDatabaseAnalytics.DataOciRecoveryProtectedDatabaseAnalyticsProtectedDatabaseAnalyticsCollectionItems\"}", isOptional: true)]
        public virtual oci.DataOciRecoveryProtectedDatabaseAnalytics.IDataOciRecoveryProtectedDatabaseAnalyticsProtectedDatabaseAnalyticsCollectionItems? InternalValue
        {
            get => GetInstanceProperty<oci.DataOciRecoveryProtectedDatabaseAnalytics.IDataOciRecoveryProtectedDatabaseAnalyticsProtectedDatabaseAnalyticsCollectionItems?>();
            set => SetInstanceProperty(value);
        }
    }
}
