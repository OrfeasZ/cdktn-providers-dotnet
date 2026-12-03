using Amazon.JSII.Runtime.Deputy;

#pragma warning disable CS0672,CS0809,CS1591

namespace azurerm.DataAzurermMachineLearningRegistry
{
    /// <summary>Represents a {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/data-sources/machine_learning_registry azurerm_machine_learning_registry}.</summary>
    [JsiiClass(nativeType: typeof(azurerm.DataAzurermMachineLearningRegistry.DataAzurermMachineLearningRegistry), fullyQualifiedName: "azurerm.dataAzurermMachineLearningRegistry.DataAzurermMachineLearningRegistry", parametersJson: "[{\"docs\":{\"summary\":\"The scope in which to define this construct.\"},\"name\":\"scope\",\"type\":{\"fqn\":\"constructs.Construct\"}},{\"docs\":{\"remarks\":\"Must be unique amongst siblings in the same scope\",\"summary\":\"The scoped construct ID.\"},\"name\":\"id\",\"type\":{\"primitive\":\"string\"}},{\"name\":\"config\",\"type\":{\"fqn\":\"azurerm.dataAzurermMachineLearningRegistry.DataAzurermMachineLearningRegistryConfig\"}}]")]
    public class DataAzurermMachineLearningRegistry : Io.Cdktn.TerraformDataSource
    {
        /// <summary>Create a new {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/data-sources/machine_learning_registry azurerm_machine_learning_registry} Data Source.</summary>
        /// <param name="scope">The scope in which to define this construct.</param>
        /// <param name="id">The scoped construct ID.</param>
        public DataAzurermMachineLearningRegistry(Constructs.Construct scope, string id, azurerm.DataAzurermMachineLearningRegistry.IDataAzurermMachineLearningRegistryConfig config): base(_MakeDeputyProps(scope, id, config))
        {
        }

        [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
        private static DeputyProps _MakeDeputyProps(Constructs.Construct scope, string id, azurerm.DataAzurermMachineLearningRegistry.IDataAzurermMachineLearningRegistryConfig config)
        {
            return new DeputyProps(new object?[]{scope, id, config});
        }

        /// <summary>Used by jsii to construct an instance of this class from a Javascript-owned object reference</summary>
        /// <param name="reference">The Javascript-owned object reference</param>
        [System.ComponentModel.EditorBrowsable(System.ComponentModel.EditorBrowsableState.Never)]
        protected DataAzurermMachineLearningRegistry(ByRefValue reference): base(reference)
        {
        }

        /// <summary>Used by jsii to construct an instance of this class from DeputyProps</summary>
        /// <param name="props">The deputy props</param>
        [System.ComponentModel.EditorBrowsable(System.ComponentModel.EditorBrowsableState.Never)]
        protected DataAzurermMachineLearningRegistry(DeputyProps props): base(props)
        {
        }

        /// <summary>Generates CDKTN code for importing a DataAzurermMachineLearningRegistry resource upon running "cdktn plan &lt;stack-name&gt;".</summary>
        /// <param name="scope">The scope in which to define this construct.</param>
        /// <param name="importToId">The construct id used in the generated config for the DataAzurermMachineLearningRegistry to import.</param>
        /// <param name="importFromId">The id of the existing DataAzurermMachineLearningRegistry that should be imported.</param>
        /// <param name="provider">? Optional instance of the provider where the DataAzurermMachineLearningRegistry to import is found.</param>
        [JsiiMethod(name: "generateConfigForImport", returnsJson: "{\"type\":{\"fqn\":\"cdktn.ImportableResource\"}}", parametersJson: "[{\"docs\":{\"summary\":\"The scope in which to define this construct.\"},\"name\":\"scope\",\"type\":{\"fqn\":\"constructs.Construct\"}},{\"docs\":{\"summary\":\"The construct id used in the generated config for the DataAzurermMachineLearningRegistry to import.\"},\"name\":\"importToId\",\"type\":{\"primitive\":\"string\"}},{\"docs\":{\"remarks\":\"Refer to the {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/data-sources/machine_learning_registry#import import section} in the documentation of this resource for the id to use\",\"summary\":\"The id of the existing DataAzurermMachineLearningRegistry that should be imported.\"},\"name\":\"importFromId\",\"type\":{\"primitive\":\"string\"}},{\"docs\":{\"summary\":\"? Optional instance of the provider where the DataAzurermMachineLearningRegistry to import is found.\"},\"name\":\"provider\",\"optional\":true,\"type\":{\"fqn\":\"cdktn.TerraformProvider\"}}]")]
        public static Io.Cdktn.ImportableResource GenerateConfigForImport(Constructs.Construct scope, string importToId, string importFromId, Io.Cdktn.TerraformProvider? provider = null)
        {
            return InvokeStaticMethod<Io.Cdktn.ImportableResource>(typeof(azurerm.DataAzurermMachineLearningRegistry.DataAzurermMachineLearningRegistry), new System.Type[]{typeof(Constructs.Construct), typeof(string), typeof(string), typeof(Io.Cdktn.TerraformProvider)}, new object?[]{scope, importToId, importFromId, provider})!;
        }

        [JsiiMethod(name: "putTimeouts", parametersJson: "[{\"name\":\"value\",\"type\":{\"fqn\":\"azurerm.dataAzurermMachineLearningRegistry.DataAzurermMachineLearningRegistryTimeouts\"}}]")]
        public virtual void PutTimeouts(azurerm.DataAzurermMachineLearningRegistry.IDataAzurermMachineLearningRegistryTimeouts @value)
        {
            InvokeInstanceVoidMethod(new System.Type[]{typeof(azurerm.DataAzurermMachineLearningRegistry.IDataAzurermMachineLearningRegistryTimeouts)}, new object[]{@value});
        }

        [JsiiMethod(name: "resetId")]
        public virtual void ResetId()
        {
            InvokeInstanceVoidMethod(new System.Type[]{}, new object[]{});
        }

        [JsiiMethod(name: "resetTimeouts")]
        public virtual void ResetTimeouts()
        {
            InvokeInstanceVoidMethod(new System.Type[]{}, new object[]{});
        }

        [JsiiMethod(name: "synthesizeAttributes", returnsJson: "{\"type\":{\"collection\":{\"elementtype\":{\"primitive\":\"any\"},\"kind\":\"map\"}}}")]
        protected override System.Collections.Generic.IDictionary<string, object> SynthesizeAttributes()
        {
            return InvokeInstanceMethod<System.Collections.Generic.IDictionary<string, object>>(new System.Type[]{}, new object[]{})!;
        }

        [JsiiMethod(name: "synthesizeHclAttributes", returnsJson: "{\"type\":{\"collection\":{\"elementtype\":{\"primitive\":\"any\"},\"kind\":\"map\"}}}")]
        protected override System.Collections.Generic.IDictionary<string, object> SynthesizeHclAttributes()
        {
            return InvokeInstanceMethod<System.Collections.Generic.IDictionary<string, object>>(new System.Type[]{}, new object[]{})!;
        }

        [JsiiProperty(name: "tfResourceType", typeJson: "{\"primitive\":\"string\"}")]
        public static string TfResourceType
        {
            get;
        }
        = GetStaticProperty<string>(typeof(azurerm.DataAzurermMachineLearningRegistry.DataAzurermMachineLearningRegistry))!;

        [JsiiProperty(name: "discoveryUrl", typeJson: "{\"primitive\":\"string\"}")]
        public virtual string DiscoveryUrl
        {
            get => GetInstanceProperty<string>()!;
        }

        [JsiiProperty(name: "identity", typeJson: "{\"fqn\":\"azurerm.dataAzurermMachineLearningRegistry.DataAzurermMachineLearningRegistryIdentityList\"}")]
        public virtual azurerm.DataAzurermMachineLearningRegistry.DataAzurermMachineLearningRegistryIdentityList Identity
        {
            get => GetInstanceProperty<azurerm.DataAzurermMachineLearningRegistry.DataAzurermMachineLearningRegistryIdentityList>()!;
        }

        [JsiiProperty(name: "intellectualPropertyPublisher", typeJson: "{\"primitive\":\"string\"}")]
        public virtual string IntellectualPropertyPublisher
        {
            get => GetInstanceProperty<string>()!;
        }

        [JsiiProperty(name: "location", typeJson: "{\"primitive\":\"string\"}")]
        public virtual string Location
        {
            get => GetInstanceProperty<string>()!;
        }

        [JsiiProperty(name: "machineLearningFlowRegistryUri", typeJson: "{\"primitive\":\"string\"}")]
        public virtual string MachineLearningFlowRegistryUri
        {
            get => GetInstanceProperty<string>()!;
        }

        [JsiiProperty(name: "managedResourceGroupId", typeJson: "{\"primitive\":\"string\"}")]
        public virtual string ManagedResourceGroupId
        {
            get => GetInstanceProperty<string>()!;
        }

        [JsiiProperty(name: "publicNetworkAccess", typeJson: "{\"primitive\":\"string\"}")]
        public virtual string PublicNetworkAccess
        {
            get => GetInstanceProperty<string>()!;
        }

        [JsiiProperty(name: "replicationRegions", typeJson: "{\"fqn\":\"azurerm.dataAzurermMachineLearningRegistry.DataAzurermMachineLearningRegistryReplicationRegionsList\"}")]
        public virtual azurerm.DataAzurermMachineLearningRegistry.DataAzurermMachineLearningRegistryReplicationRegionsList ReplicationRegions
        {
            get => GetInstanceProperty<azurerm.DataAzurermMachineLearningRegistry.DataAzurermMachineLearningRegistryReplicationRegionsList>()!;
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

        [JsiiProperty(name: "tags", typeJson: "{\"fqn\":\"cdktn.StringMap\"}")]
        public virtual Io.Cdktn.StringMap Tags
        {
            get => GetInstanceProperty<Io.Cdktn.StringMap>()!;
        }

        [JsiiProperty(name: "timeouts", typeJson: "{\"fqn\":\"azurerm.dataAzurermMachineLearningRegistry.DataAzurermMachineLearningRegistryTimeoutsOutputReference\"}")]
        public virtual azurerm.DataAzurermMachineLearningRegistry.DataAzurermMachineLearningRegistryTimeoutsOutputReference Timeouts
        {
            get => GetInstanceProperty<azurerm.DataAzurermMachineLearningRegistry.DataAzurermMachineLearningRegistryTimeoutsOutputReference>()!;
        }

        [JsiiOptional]
        [JsiiProperty(name: "idInput", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
        public virtual string? IdInput
        {
            get => GetInstanceProperty<string?>();
        }

        [JsiiOptional]
        [JsiiProperty(name: "nameInput", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
        public virtual string? NameInput
        {
            get => GetInstanceProperty<string?>();
        }

        [JsiiOptional]
        [JsiiProperty(name: "resourceGroupNameInput", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
        public virtual string? ResourceGroupNameInput
        {
            get => GetInstanceProperty<string?>();
        }

        /// <remarks>
        /// <para>Type union: either <see cref="Io.Cdktn.IResolvable" /> or <see cref="azurerm.DataAzurermMachineLearningRegistry.IDataAzurermMachineLearningRegistryTimeouts" /></para>
        /// </remarks>
        [JsiiOptional]
        [JsiiProperty(name: "timeoutsInput", typeJson: "{\"union\":{\"types\":[{\"fqn\":\"cdktn.IResolvable\"},{\"fqn\":\"azurerm.dataAzurermMachineLearningRegistry.DataAzurermMachineLearningRegistryTimeouts\"}]}}", isOptional: true)]
        public virtual object? TimeoutsInput
        {
            get => GetInstanceProperty<object?>();
        }

        [JsiiProperty(name: "id", typeJson: "{\"primitive\":\"string\"}")]
        public virtual string Id
        {
            get => GetInstanceProperty<string>()!;
            set => SetInstanceProperty(value);
        }

        [JsiiProperty(name: "name", typeJson: "{\"primitive\":\"string\"}")]
        public virtual string Name
        {
            get => GetInstanceProperty<string>()!;
            set => SetInstanceProperty(value);
        }

        [JsiiProperty(name: "resourceGroupName", typeJson: "{\"primitive\":\"string\"}")]
        public virtual string ResourceGroupName
        {
            get => GetInstanceProperty<string>()!;
            set => SetInstanceProperty(value);
        }
    }
}
