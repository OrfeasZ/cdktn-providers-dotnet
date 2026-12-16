using Amazon.JSII.Runtime.Deputy;

#pragma warning disable CS0672,CS0809,CS1591

namespace oci.DataOciCapacityManagementOccmDemandSignalDeliveryHoldingAvailabilities
{
    [JsiiClass(nativeType: typeof(oci.DataOciCapacityManagementOccmDemandSignalDeliveryHoldingAvailabilities.DataOciCapacityManagementOccmDemandSignalDeliveryHoldingAvailabilitiesOccmDemandSignalDeliveryHoldingAvailabilityCollectionItemsOutputReference), fullyQualifiedName: "oci.dataOciCapacityManagementOccmDemandSignalDeliveryHoldingAvailabilities.DataOciCapacityManagementOccmDemandSignalDeliveryHoldingAvailabilitiesOccmDemandSignalDeliveryHoldingAvailabilityCollectionItemsOutputReference", parametersJson: "[{\"docs\":{\"summary\":\"The parent resource.\"},\"name\":\"terraformResource\",\"type\":{\"fqn\":\"cdktn.IInterpolatingParent\"}},{\"docs\":{\"summary\":\"The attribute on the parent resource this class is referencing.\"},\"name\":\"terraformAttribute\",\"type\":{\"primitive\":\"string\"}},{\"docs\":{\"summary\":\"the index of this item in the list.\"},\"name\":\"complexObjectIndex\",\"type\":{\"primitive\":\"number\"}},{\"docs\":{\"summary\":\"whether the list is wrapping a set (will add tolist() to be able to access an item via an index).\"},\"name\":\"complexObjectIsFromSet\",\"type\":{\"primitive\":\"boolean\"}}]")]
    public class DataOciCapacityManagementOccmDemandSignalDeliveryHoldingAvailabilitiesOccmDemandSignalDeliveryHoldingAvailabilityCollectionItemsOutputReference : Io.Cdktn.ComplexObject
    {
        /// <param name="terraformResource">The parent resource.</param>
        /// <param name="terraformAttribute">The attribute on the parent resource this class is referencing.</param>
        /// <param name="complexObjectIndex">the index of this item in the list.</param>
        /// <param name="complexObjectIsFromSet">whether the list is wrapping a set (will add tolist() to be able to access an item via an index).</param>
        public DataOciCapacityManagementOccmDemandSignalDeliveryHoldingAvailabilitiesOccmDemandSignalDeliveryHoldingAvailabilityCollectionItemsOutputReference(Io.Cdktn.IInterpolatingParent terraformResource, string terraformAttribute, double complexObjectIndex, bool complexObjectIsFromSet): base(_MakeDeputyProps(terraformResource, terraformAttribute, complexObjectIndex, complexObjectIsFromSet))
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
        protected DataOciCapacityManagementOccmDemandSignalDeliveryHoldingAvailabilitiesOccmDemandSignalDeliveryHoldingAvailabilityCollectionItemsOutputReference(ByRefValue reference): base(reference)
        {
        }

        /// <summary>Used by jsii to construct an instance of this class from DeputyProps</summary>
        /// <param name="props">The deputy props</param>
        [System.ComponentModel.EditorBrowsable(System.ComponentModel.EditorBrowsableState.Never)]
        protected DataOciCapacityManagementOccmDemandSignalDeliveryHoldingAvailabilitiesOccmDemandSignalDeliveryHoldingAvailabilityCollectionItemsOutputReference(DeputyProps props): base(props)
        {
        }

        [JsiiProperty(name: "compartmentId", typeJson: "{\"primitive\":\"string\"}")]
        public virtual string CompartmentId
        {
            get => GetInstanceProperty<string>()!;
        }

        [JsiiProperty(name: "context", typeJson: "{\"fqn\":\"oci.dataOciCapacityManagementOccmDemandSignalDeliveryHoldingAvailabilities.DataOciCapacityManagementOccmDemandSignalDeliveryHoldingAvailabilitiesOccmDemandSignalDeliveryHoldingAvailabilityCollectionItemsContextList\"}")]
        public virtual oci.DataOciCapacityManagementOccmDemandSignalDeliveryHoldingAvailabilities.DataOciCapacityManagementOccmDemandSignalDeliveryHoldingAvailabilitiesOccmDemandSignalDeliveryHoldingAvailabilityCollectionItemsContextList Context
        {
            get => GetInstanceProperty<oci.DataOciCapacityManagementOccmDemandSignalDeliveryHoldingAvailabilities.DataOciCapacityManagementOccmDemandSignalDeliveryHoldingAvailabilitiesOccmDemandSignalDeliveryHoldingAvailabilityCollectionItemsContextList>()!;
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

        [JsiiProperty(name: "expiryIntervalInDays", typeJson: "{\"primitive\":\"string\"}")]
        public virtual string ExpiryIntervalInDays
        {
            get => GetInstanceProperty<string>()!;
        }

        [JsiiProperty(name: "holdingQuantity", typeJson: "{\"primitive\":\"string\"}")]
        public virtual string HoldingQuantity
        {
            get => GetInstanceProperty<string>()!;
        }

        [JsiiProperty(name: "sourceLocation", typeJson: "{\"fqn\":\"oci.dataOciCapacityManagementOccmDemandSignalDeliveryHoldingAvailabilities.DataOciCapacityManagementOccmDemandSignalDeliveryHoldingAvailabilitiesOccmDemandSignalDeliveryHoldingAvailabilityCollectionItemsSourceLocationList\"}")]
        public virtual oci.DataOciCapacityManagementOccmDemandSignalDeliveryHoldingAvailabilities.DataOciCapacityManagementOccmDemandSignalDeliveryHoldingAvailabilitiesOccmDemandSignalDeliveryHoldingAvailabilityCollectionItemsSourceLocationList SourceLocation
        {
            get => GetInstanceProperty<oci.DataOciCapacityManagementOccmDemandSignalDeliveryHoldingAvailabilities.DataOciCapacityManagementOccmDemandSignalDeliveryHoldingAvailabilitiesOccmDemandSignalDeliveryHoldingAvailabilityCollectionItemsSourceLocationList>()!;
        }

        [JsiiProperty(name: "systemTags", typeJson: "{\"fqn\":\"cdktn.StringMap\"}")]
        public virtual Io.Cdktn.StringMap SystemTags
        {
            get => GetInstanceProperty<Io.Cdktn.StringMap>()!;
        }

        [JsiiProperty(name: "timeAvailable", typeJson: "{\"primitive\":\"string\"}")]
        public virtual string TimeAvailable
        {
            get => GetInstanceProperty<string>()!;
        }

        [JsiiProperty(name: "timeExpires", typeJson: "{\"primitive\":\"string\"}")]
        public virtual string TimeExpires
        {
            get => GetInstanceProperty<string>()!;
        }

        [JsiiProperty(name: "timeOciCommitted", typeJson: "{\"primitive\":\"string\"}")]
        public virtual string TimeOciCommitted
        {
            get => GetInstanceProperty<string>()!;
        }

        [JsiiProperty(name: "timeUpdated", typeJson: "{\"primitive\":\"string\"}")]
        public virtual string TimeUpdated
        {
            get => GetInstanceProperty<string>()!;
        }

        [JsiiOptional]
        [JsiiProperty(name: "internalValue", typeJson: "{\"fqn\":\"oci.dataOciCapacityManagementOccmDemandSignalDeliveryHoldingAvailabilities.DataOciCapacityManagementOccmDemandSignalDeliveryHoldingAvailabilitiesOccmDemandSignalDeliveryHoldingAvailabilityCollectionItems\"}", isOptional: true)]
        public virtual oci.DataOciCapacityManagementOccmDemandSignalDeliveryHoldingAvailabilities.IDataOciCapacityManagementOccmDemandSignalDeliveryHoldingAvailabilitiesOccmDemandSignalDeliveryHoldingAvailabilityCollectionItems? InternalValue
        {
            get => GetInstanceProperty<oci.DataOciCapacityManagementOccmDemandSignalDeliveryHoldingAvailabilities.IDataOciCapacityManagementOccmDemandSignalDeliveryHoldingAvailabilitiesOccmDemandSignalDeliveryHoldingAvailabilityCollectionItems?>();
            set => SetInstanceProperty(value);
        }
    }
}
