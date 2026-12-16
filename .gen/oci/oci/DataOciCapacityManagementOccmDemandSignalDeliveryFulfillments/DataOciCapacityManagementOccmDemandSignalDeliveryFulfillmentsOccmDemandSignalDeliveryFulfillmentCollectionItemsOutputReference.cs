using Amazon.JSII.Runtime.Deputy;

#pragma warning disable CS0672,CS0809,CS1591

namespace oci.DataOciCapacityManagementOccmDemandSignalDeliveryFulfillments
{
    [JsiiClass(nativeType: typeof(oci.DataOciCapacityManagementOccmDemandSignalDeliveryFulfillments.DataOciCapacityManagementOccmDemandSignalDeliveryFulfillmentsOccmDemandSignalDeliveryFulfillmentCollectionItemsOutputReference), fullyQualifiedName: "oci.dataOciCapacityManagementOccmDemandSignalDeliveryFulfillments.DataOciCapacityManagementOccmDemandSignalDeliveryFulfillmentsOccmDemandSignalDeliveryFulfillmentCollectionItemsOutputReference", parametersJson: "[{\"docs\":{\"summary\":\"The parent resource.\"},\"name\":\"terraformResource\",\"type\":{\"fqn\":\"cdktn.IInterpolatingParent\"}},{\"docs\":{\"summary\":\"The attribute on the parent resource this class is referencing.\"},\"name\":\"terraformAttribute\",\"type\":{\"primitive\":\"string\"}},{\"docs\":{\"summary\":\"the index of this item in the list.\"},\"name\":\"complexObjectIndex\",\"type\":{\"primitive\":\"number\"}},{\"docs\":{\"summary\":\"whether the list is wrapping a set (will add tolist() to be able to access an item via an index).\"},\"name\":\"complexObjectIsFromSet\",\"type\":{\"primitive\":\"boolean\"}}]")]
    public class DataOciCapacityManagementOccmDemandSignalDeliveryFulfillmentsOccmDemandSignalDeliveryFulfillmentCollectionItemsOutputReference : Io.Cdktn.ComplexObject
    {
        /// <param name="terraformResource">The parent resource.</param>
        /// <param name="terraformAttribute">The attribute on the parent resource this class is referencing.</param>
        /// <param name="complexObjectIndex">the index of this item in the list.</param>
        /// <param name="complexObjectIsFromSet">whether the list is wrapping a set (will add tolist() to be able to access an item via an index).</param>
        public DataOciCapacityManagementOccmDemandSignalDeliveryFulfillmentsOccmDemandSignalDeliveryFulfillmentCollectionItemsOutputReference(Io.Cdktn.IInterpolatingParent terraformResource, string terraformAttribute, double complexObjectIndex, bool complexObjectIsFromSet): base(_MakeDeputyProps(terraformResource, terraformAttribute, complexObjectIndex, complexObjectIsFromSet))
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
        protected DataOciCapacityManagementOccmDemandSignalDeliveryFulfillmentsOccmDemandSignalDeliveryFulfillmentCollectionItemsOutputReference(ByRefValue reference): base(reference)
        {
        }

        /// <summary>Used by jsii to construct an instance of this class from DeputyProps</summary>
        /// <param name="props">The deputy props</param>
        [System.ComponentModel.EditorBrowsable(System.ComponentModel.EditorBrowsableState.Never)]
        protected DataOciCapacityManagementOccmDemandSignalDeliveryFulfillmentsOccmDemandSignalDeliveryFulfillmentCollectionItemsOutputReference(DeputyProps props): base(props)
        {
        }

        [JsiiProperty(name: "compartmentId", typeJson: "{\"primitive\":\"string\"}")]
        public virtual string CompartmentId
        {
            get => GetInstanceProperty<string>()!;
        }

        [JsiiProperty(name: "delayedQuantity", typeJson: "{\"primitive\":\"string\"}")]
        public virtual string DelayedQuantity
        {
            get => GetInstanceProperty<string>()!;
        }

        [JsiiProperty(name: "demandSignalDeliveryId", typeJson: "{\"primitive\":\"string\"}")]
        public virtual string DemandSignalDeliveryId
        {
            get => GetInstanceProperty<string>()!;
        }

        [JsiiProperty(name: "demandSignalId", typeJson: "{\"primitive\":\"string\"}")]
        public virtual string DemandSignalId
        {
            get => GetInstanceProperty<string>()!;
        }

        [JsiiProperty(name: "demandSignalItemId", typeJson: "{\"primitive\":\"string\"}")]
        public virtual string DemandSignalItemId
        {
            get => GetInstanceProperty<string>()!;
        }

        [JsiiProperty(name: "ociCommittedQuantity", typeJson: "{\"primitive\":\"string\"}")]
        public virtual string OciCommittedQuantity
        {
            get => GetInstanceProperty<string>()!;
        }

        [JsiiProperty(name: "overdueQuantity", typeJson: "{\"primitive\":\"string\"}")]
        public virtual string OverdueQuantity
        {
            get => GetInstanceProperty<string>()!;
        }

        [JsiiProperty(name: "pendingSupplyQuantity", typeJson: "{\"primitive\":\"string\"}")]
        public virtual string PendingSupplyQuantity
        {
            get => GetInstanceProperty<string>()!;
        }

        [JsiiProperty(name: "remainingQuantity", typeJson: "{\"primitive\":\"string\"}")]
        public virtual string RemainingQuantity
        {
            get => GetInstanceProperty<string>()!;
        }

        [JsiiProperty(name: "requestableQuantity", typeJson: "{\"primitive\":\"string\"}")]
        public virtual string RequestableQuantity
        {
            get => GetInstanceProperty<string>()!;
        }

        [JsiiProperty(name: "status", typeJson: "{\"primitive\":\"string\"}")]
        public virtual string Status
        {
            get => GetInstanceProperty<string>()!;
        }

        [JsiiProperty(name: "suppliedQuantity", typeJson: "{\"primitive\":\"string\"}")]
        public virtual string SuppliedQuantity
        {
            get => GetInstanceProperty<string>()!;
        }

        [JsiiProperty(name: "systemTags", typeJson: "{\"fqn\":\"cdktn.StringMap\"}")]
        public virtual Io.Cdktn.StringMap SystemTags
        {
            get => GetInstanceProperty<Io.Cdktn.StringMap>()!;
        }

        [JsiiOptional]
        [JsiiProperty(name: "internalValue", typeJson: "{\"fqn\":\"oci.dataOciCapacityManagementOccmDemandSignalDeliveryFulfillments.DataOciCapacityManagementOccmDemandSignalDeliveryFulfillmentsOccmDemandSignalDeliveryFulfillmentCollectionItems\"}", isOptional: true)]
        public virtual oci.DataOciCapacityManagementOccmDemandSignalDeliveryFulfillments.IDataOciCapacityManagementOccmDemandSignalDeliveryFulfillmentsOccmDemandSignalDeliveryFulfillmentCollectionItems? InternalValue
        {
            get => GetInstanceProperty<oci.DataOciCapacityManagementOccmDemandSignalDeliveryFulfillments.IDataOciCapacityManagementOccmDemandSignalDeliveryFulfillmentsOccmDemandSignalDeliveryFulfillmentCollectionItems?>();
            set => SetInstanceProperty(value);
        }
    }
}
