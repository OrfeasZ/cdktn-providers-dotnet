using Amazon.JSII.Runtime.Deputy;

#pragma warning disable CS0672,CS0809,CS1591

namespace azurerm.DataAzurermMachineLearningRegistry
{
    [JsiiClass(nativeType: typeof(azurerm.DataAzurermMachineLearningRegistry.DataAzurermMachineLearningRegistryReplicationRegionsOutputReference), fullyQualifiedName: "azurerm.dataAzurermMachineLearningRegistry.DataAzurermMachineLearningRegistryReplicationRegionsOutputReference", parametersJson: "[{\"docs\":{\"summary\":\"The parent resource.\"},\"name\":\"terraformResource\",\"type\":{\"fqn\":\"cdktn.IInterpolatingParent\"}},{\"docs\":{\"summary\":\"The attribute on the parent resource this class is referencing.\"},\"name\":\"terraformAttribute\",\"type\":{\"primitive\":\"string\"}},{\"docs\":{\"summary\":\"the index of this item in the list.\"},\"name\":\"complexObjectIndex\",\"type\":{\"primitive\":\"number\"}},{\"docs\":{\"summary\":\"whether the list is wrapping a set (will add tolist() to be able to access an item via an index).\"},\"name\":\"complexObjectIsFromSet\",\"type\":{\"primitive\":\"boolean\"}}]")]
    public class DataAzurermMachineLearningRegistryReplicationRegionsOutputReference : Io.Cdktn.ComplexObject
    {
        /// <param name="terraformResource">The parent resource.</param>
        /// <param name="terraformAttribute">The attribute on the parent resource this class is referencing.</param>
        /// <param name="complexObjectIndex">the index of this item in the list.</param>
        /// <param name="complexObjectIsFromSet">whether the list is wrapping a set (will add tolist() to be able to access an item via an index).</param>
        public DataAzurermMachineLearningRegistryReplicationRegionsOutputReference(Io.Cdktn.IInterpolatingParent terraformResource, string terraformAttribute, double complexObjectIndex, bool complexObjectIsFromSet): base(_MakeDeputyProps(terraformResource, terraformAttribute, complexObjectIndex, complexObjectIsFromSet))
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
        protected DataAzurermMachineLearningRegistryReplicationRegionsOutputReference(ByRefValue reference): base(reference)
        {
        }

        /// <summary>Used by jsii to construct an instance of this class from DeputyProps</summary>
        /// <param name="props">The deputy props</param>
        [System.ComponentModel.EditorBrowsable(System.ComponentModel.EditorBrowsableState.Never)]
        protected DataAzurermMachineLearningRegistryReplicationRegionsOutputReference(DeputyProps props): base(props)
        {
        }

        [JsiiProperty(name: "location", typeJson: "{\"primitive\":\"string\"}")]
        public virtual string Location
        {
            get => GetInstanceProperty<string>()!;
        }

        [JsiiProperty(name: "systemCreatedContainerRegistryId", typeJson: "{\"primitive\":\"string\"}")]
        public virtual string SystemCreatedContainerRegistryId
        {
            get => GetInstanceProperty<string>()!;
        }

        [JsiiProperty(name: "systemCreatedContainerRegistryName", typeJson: "{\"primitive\":\"string\"}")]
        public virtual string SystemCreatedContainerRegistryName
        {
            get => GetInstanceProperty<string>()!;
        }

        [JsiiProperty(name: "systemCreatedStorageAccountHierarchicalNamespaceEnabled", typeJson: "{\"fqn\":\"cdktn.IResolvable\"}")]
        public virtual Io.Cdktn.IResolvable SystemCreatedStorageAccountHierarchicalNamespaceEnabled
        {
            get => GetInstanceProperty<Io.Cdktn.IResolvable>()!;
        }

        [JsiiProperty(name: "systemCreatedStorageAccountId", typeJson: "{\"primitive\":\"string\"}")]
        public virtual string SystemCreatedStorageAccountId
        {
            get => GetInstanceProperty<string>()!;
        }

        [JsiiProperty(name: "systemCreatedStorageAccountName", typeJson: "{\"primitive\":\"string\"}")]
        public virtual string SystemCreatedStorageAccountName
        {
            get => GetInstanceProperty<string>()!;
        }

        [JsiiProperty(name: "systemCreatedStorageAccountType", typeJson: "{\"primitive\":\"string\"}")]
        public virtual string SystemCreatedStorageAccountType
        {
            get => GetInstanceProperty<string>()!;
        }

        [JsiiOptional]
        [JsiiProperty(name: "internalValue", typeJson: "{\"fqn\":\"azurerm.dataAzurermMachineLearningRegistry.DataAzurermMachineLearningRegistryReplicationRegions\"}", isOptional: true)]
        public virtual azurerm.DataAzurermMachineLearningRegistry.IDataAzurermMachineLearningRegistryReplicationRegions? InternalValue
        {
            get => GetInstanceProperty<azurerm.DataAzurermMachineLearningRegistry.IDataAzurermMachineLearningRegistryReplicationRegions?>();
            set => SetInstanceProperty(value);
        }
    }
}
