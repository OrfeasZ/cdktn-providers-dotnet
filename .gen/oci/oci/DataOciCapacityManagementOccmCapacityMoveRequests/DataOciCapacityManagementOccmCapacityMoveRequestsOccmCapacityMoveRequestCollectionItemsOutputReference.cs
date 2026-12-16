using Amazon.JSII.Runtime.Deputy;

#pragma warning disable CS0672,CS0809,CS1591

namespace oci.DataOciCapacityManagementOccmCapacityMoveRequests
{
    [JsiiClass(nativeType: typeof(oci.DataOciCapacityManagementOccmCapacityMoveRequests.DataOciCapacityManagementOccmCapacityMoveRequestsOccmCapacityMoveRequestCollectionItemsOutputReference), fullyQualifiedName: "oci.dataOciCapacityManagementOccmCapacityMoveRequests.DataOciCapacityManagementOccmCapacityMoveRequestsOccmCapacityMoveRequestCollectionItemsOutputReference", parametersJson: "[{\"docs\":{\"summary\":\"The parent resource.\"},\"name\":\"terraformResource\",\"type\":{\"fqn\":\"cdktn.IInterpolatingParent\"}},{\"docs\":{\"summary\":\"The attribute on the parent resource this class is referencing.\"},\"name\":\"terraformAttribute\",\"type\":{\"primitive\":\"string\"}},{\"docs\":{\"summary\":\"the index of this item in the list.\"},\"name\":\"complexObjectIndex\",\"type\":{\"primitive\":\"number\"}},{\"docs\":{\"summary\":\"whether the list is wrapping a set (will add tolist() to be able to access an item via an index).\"},\"name\":\"complexObjectIsFromSet\",\"type\":{\"primitive\":\"boolean\"}}]")]
    public class DataOciCapacityManagementOccmCapacityMoveRequestsOccmCapacityMoveRequestCollectionItemsOutputReference : Io.Cdktn.ComplexObject
    {
        /// <param name="terraformResource">The parent resource.</param>
        /// <param name="terraformAttribute">The attribute on the parent resource this class is referencing.</param>
        /// <param name="complexObjectIndex">the index of this item in the list.</param>
        /// <param name="complexObjectIsFromSet">whether the list is wrapping a set (will add tolist() to be able to access an item via an index).</param>
        public DataOciCapacityManagementOccmCapacityMoveRequestsOccmCapacityMoveRequestCollectionItemsOutputReference(Io.Cdktn.IInterpolatingParent terraformResource, string terraformAttribute, double complexObjectIndex, bool complexObjectIsFromSet): base(_MakeDeputyProps(terraformResource, terraformAttribute, complexObjectIndex, complexObjectIsFromSet))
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
        protected DataOciCapacityManagementOccmCapacityMoveRequestsOccmCapacityMoveRequestCollectionItemsOutputReference(ByRefValue reference): base(reference)
        {
        }

        /// <summary>Used by jsii to construct an instance of this class from DeputyProps</summary>
        /// <param name="props">The deputy props</param>
        [System.ComponentModel.EditorBrowsable(System.ComponentModel.EditorBrowsableState.Never)]
        protected DataOciCapacityManagementOccmCapacityMoveRequestsOccmCapacityMoveRequestCollectionItemsOutputReference(DeputyProps props): base(props)
        {
        }

        [JsiiProperty(name: "capacityMoveRequestId", typeJson: "{\"primitive\":\"string\"}")]
        public virtual string CapacityMoveRequestId
        {
            get => GetInstanceProperty<string>()!;
        }

        [JsiiProperty(name: "compartmentId", typeJson: "{\"primitive\":\"string\"}")]
        public virtual string CompartmentId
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

        [JsiiProperty(name: "lifecycleDetails", typeJson: "{\"primitive\":\"string\"}")]
        public virtual string LifecycleDetails
        {
            get => GetInstanceProperty<string>()!;
        }

        [JsiiProperty(name: "outstandingQuantity", typeJson: "{\"primitive\":\"string\"}")]
        public virtual string OutstandingQuantity
        {
            get => GetInstanceProperty<string>()!;
        }

        [JsiiProperty(name: "requestedQuantity", typeJson: "{\"primitive\":\"string\"}")]
        public virtual string RequestedQuantity
        {
            get => GetInstanceProperty<string>()!;
        }

        [JsiiProperty(name: "requestReason", typeJson: "{\"primitive\":\"string\"}")]
        public virtual string RequestReason
        {
            get => GetInstanceProperty<string>()!;
        }

        [JsiiProperty(name: "state", typeJson: "{\"primitive\":\"string\"}")]
        public virtual string State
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

        [JsiiProperty(name: "timeCompleted", typeJson: "{\"primitive\":\"string\"}")]
        public virtual string TimeCompleted
        {
            get => GetInstanceProperty<string>()!;
        }

        [JsiiProperty(name: "timeCreated", typeJson: "{\"primitive\":\"string\"}")]
        public virtual string TimeCreated
        {
            get => GetInstanceProperty<string>()!;
        }

        [JsiiProperty(name: "timeUpdated", typeJson: "{\"primitive\":\"string\"}")]
        public virtual string TimeUpdated
        {
            get => GetInstanceProperty<string>()!;
        }

        [JsiiOptional]
        [JsiiProperty(name: "internalValue", typeJson: "{\"fqn\":\"oci.dataOciCapacityManagementOccmCapacityMoveRequests.DataOciCapacityManagementOccmCapacityMoveRequestsOccmCapacityMoveRequestCollectionItems\"}", isOptional: true)]
        public virtual oci.DataOciCapacityManagementOccmCapacityMoveRequests.IDataOciCapacityManagementOccmCapacityMoveRequestsOccmCapacityMoveRequestCollectionItems? InternalValue
        {
            get => GetInstanceProperty<oci.DataOciCapacityManagementOccmCapacityMoveRequests.IDataOciCapacityManagementOccmCapacityMoveRequestsOccmCapacityMoveRequestCollectionItems?>();
            set => SetInstanceProperty(value);
        }
    }
}
