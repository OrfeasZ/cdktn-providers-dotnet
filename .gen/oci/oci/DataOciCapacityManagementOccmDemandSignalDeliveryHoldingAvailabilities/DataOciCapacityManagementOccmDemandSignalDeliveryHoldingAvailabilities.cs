using Amazon.JSII.Runtime.Deputy;

#pragma warning disable CS0672,CS0809,CS1591

namespace oci.DataOciCapacityManagementOccmDemandSignalDeliveryHoldingAvailabilities
{
    /// <summary>Represents a {@link https://registry.terraform.io/providers/oracle/oci/10.0.0/docs/data-sources/capacity_management_occm_demand_signal_delivery_holding_availabilities oci_capacity_management_occm_demand_signal_delivery_holding_availabilities}.</summary>
    [JsiiClass(nativeType: typeof(oci.DataOciCapacityManagementOccmDemandSignalDeliveryHoldingAvailabilities.DataOciCapacityManagementOccmDemandSignalDeliveryHoldingAvailabilities), fullyQualifiedName: "oci.dataOciCapacityManagementOccmDemandSignalDeliveryHoldingAvailabilities.DataOciCapacityManagementOccmDemandSignalDeliveryHoldingAvailabilities", parametersJson: "[{\"docs\":{\"summary\":\"The scope in which to define this construct.\"},\"name\":\"scope\",\"type\":{\"fqn\":\"constructs.Construct\"}},{\"docs\":{\"remarks\":\"Must be unique amongst siblings in the same scope\",\"summary\":\"The scoped construct ID.\"},\"name\":\"id\",\"type\":{\"primitive\":\"string\"}},{\"name\":\"config\",\"type\":{\"fqn\":\"oci.dataOciCapacityManagementOccmDemandSignalDeliveryHoldingAvailabilities.DataOciCapacityManagementOccmDemandSignalDeliveryHoldingAvailabilitiesConfig\"}}]")]
    public class DataOciCapacityManagementOccmDemandSignalDeliveryHoldingAvailabilities : Io.Cdktn.TerraformDataSource
    {
        /// <summary>Create a new {@link https://registry.terraform.io/providers/oracle/oci/10.0.0/docs/data-sources/capacity_management_occm_demand_signal_delivery_holding_availabilities oci_capacity_management_occm_demand_signal_delivery_holding_availabilities} Data Source.</summary>
        /// <param name="scope">The scope in which to define this construct.</param>
        /// <param name="id">The scoped construct ID.</param>
        public DataOciCapacityManagementOccmDemandSignalDeliveryHoldingAvailabilities(Constructs.Construct scope, string id, oci.DataOciCapacityManagementOccmDemandSignalDeliveryHoldingAvailabilities.IDataOciCapacityManagementOccmDemandSignalDeliveryHoldingAvailabilitiesConfig config): base(_MakeDeputyProps(scope, id, config))
        {
        }

        [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
        private static DeputyProps _MakeDeputyProps(Constructs.Construct scope, string id, oci.DataOciCapacityManagementOccmDemandSignalDeliveryHoldingAvailabilities.IDataOciCapacityManagementOccmDemandSignalDeliveryHoldingAvailabilitiesConfig config)
        {
            return new DeputyProps(new object?[]{scope, id, config});
        }

        /// <summary>Used by jsii to construct an instance of this class from a Javascript-owned object reference</summary>
        /// <param name="reference">The Javascript-owned object reference</param>
        [System.ComponentModel.EditorBrowsable(System.ComponentModel.EditorBrowsableState.Never)]
        protected DataOciCapacityManagementOccmDemandSignalDeliveryHoldingAvailabilities(ByRefValue reference): base(reference)
        {
        }

        /// <summary>Used by jsii to construct an instance of this class from DeputyProps</summary>
        /// <param name="props">The deputy props</param>
        [System.ComponentModel.EditorBrowsable(System.ComponentModel.EditorBrowsableState.Never)]
        protected DataOciCapacityManagementOccmDemandSignalDeliveryHoldingAvailabilities(DeputyProps props): base(props)
        {
        }

        /// <summary>Generates CDKTN code for importing a DataOciCapacityManagementOccmDemandSignalDeliveryHoldingAvailabilities resource upon running "cdktn plan &lt;stack-name&gt;".</summary>
        /// <param name="scope">The scope in which to define this construct.</param>
        /// <param name="importToId">The construct id used in the generated config for the DataOciCapacityManagementOccmDemandSignalDeliveryHoldingAvailabilities to import.</param>
        /// <param name="importFromId">The id of the existing DataOciCapacityManagementOccmDemandSignalDeliveryHoldingAvailabilities that should be imported.</param>
        /// <param name="provider">? Optional instance of the provider where the DataOciCapacityManagementOccmDemandSignalDeliveryHoldingAvailabilities to import is found.</param>
        [JsiiMethod(name: "generateConfigForImport", returnsJson: "{\"type\":{\"fqn\":\"cdktn.ImportableResource\"}}", parametersJson: "[{\"docs\":{\"summary\":\"The scope in which to define this construct.\"},\"name\":\"scope\",\"type\":{\"fqn\":\"constructs.Construct\"}},{\"docs\":{\"summary\":\"The construct id used in the generated config for the DataOciCapacityManagementOccmDemandSignalDeliveryHoldingAvailabilities to import.\"},\"name\":\"importToId\",\"type\":{\"primitive\":\"string\"}},{\"docs\":{\"remarks\":\"Refer to the {@link https://registry.terraform.io/providers/oracle/oci/10.0.0/docs/data-sources/capacity_management_occm_demand_signal_delivery_holding_availabilities#import import section} in the documentation of this resource for the id to use\",\"summary\":\"The id of the existing DataOciCapacityManagementOccmDemandSignalDeliveryHoldingAvailabilities that should be imported.\"},\"name\":\"importFromId\",\"type\":{\"primitive\":\"string\"}},{\"docs\":{\"summary\":\"? Optional instance of the provider where the DataOciCapacityManagementOccmDemandSignalDeliveryHoldingAvailabilities to import is found.\"},\"name\":\"provider\",\"optional\":true,\"type\":{\"fqn\":\"cdktn.TerraformProvider\"}}]")]
        public static Io.Cdktn.ImportableResource GenerateConfigForImport(Constructs.Construct scope, string importToId, string importFromId, Io.Cdktn.TerraformProvider? provider = null)
        {
            return InvokeStaticMethod<Io.Cdktn.ImportableResource>(typeof(oci.DataOciCapacityManagementOccmDemandSignalDeliveryHoldingAvailabilities.DataOciCapacityManagementOccmDemandSignalDeliveryHoldingAvailabilities), new System.Type[]{typeof(Constructs.Construct), typeof(string), typeof(string), typeof(Io.Cdktn.TerraformProvider)}, new object?[]{scope, importToId, importFromId, provider})!;
        }

        /// <param name="value">Type union: either <see cref="Io.Cdktn.IResolvable" /> or (<see cref="oci.DataOciCapacityManagementOccmDemandSignalDeliveryHoldingAvailabilities.IDataOciCapacityManagementOccmDemandSignalDeliveryHoldingAvailabilitiesFilter" />)[]</param>
        [JsiiMethod(name: "putFilter", parametersJson: "[{\"name\":\"value\",\"type\":{\"union\":{\"types\":[{\"fqn\":\"cdktn.IResolvable\"},{\"collection\":{\"elementtype\":{\"fqn\":\"oci.dataOciCapacityManagementOccmDemandSignalDeliveryHoldingAvailabilities.DataOciCapacityManagementOccmDemandSignalDeliveryHoldingAvailabilitiesFilter\"},\"kind\":\"array\"}}]}}}]")]
        public virtual void PutFilter(object @value)
        {
            if (Amazon.JSII.Runtime.Configuration.RuntimeTypeChecking)
            {
                switch (@value)
                {
                    case Io.Cdktn.IResolvable cast_2ed7d7:
                        break;
                    case oci.DataOciCapacityManagementOccmDemandSignalDeliveryHoldingAvailabilities.IDataOciCapacityManagementOccmDemandSignalDeliveryHoldingAvailabilitiesFilter[] cast_2ed7d7:
                        break;
                    case Amazon.JSII.Runtime.Deputy.AnonymousObject cast_2ed7d7:
                        // Not enough information to type-check...
                        break;
                    case null:
                        throw new System.ArgumentException($"Expected argument {nameof(@value)} to be one of: {typeof(Io.Cdktn.IResolvable).FullName}, {typeof(oci.DataOciCapacityManagementOccmDemandSignalDeliveryHoldingAvailabilities.IDataOciCapacityManagementOccmDemandSignalDeliveryHoldingAvailabilitiesFilter).FullName}[]; received null", nameof(@value));
                    default:
                        throw new System.ArgumentException($"Expected argument {nameof(@value)} to be one of: {typeof(Io.Cdktn.IResolvable).FullName}, {typeof(oci.DataOciCapacityManagementOccmDemandSignalDeliveryHoldingAvailabilities.IDataOciCapacityManagementOccmDemandSignalDeliveryHoldingAvailabilitiesFilter).FullName}[]; received {@value.GetType().FullName}", nameof(@value));
                }
            }
            InvokeInstanceVoidMethod(new System.Type[]{typeof(object)}, new object[]{@value});
        }

        [JsiiMethod(name: "resetFilter")]
        public virtual void ResetFilter()
        {
            InvokeInstanceVoidMethod(new System.Type[]{}, new object[]{});
        }

        [JsiiMethod(name: "resetId")]
        public virtual void ResetId()
        {
            InvokeInstanceVoidMethod(new System.Type[]{}, new object[]{});
        }

        [JsiiMethod(name: "resetOccmDemandSignalDeliveryId")]
        public virtual void ResetOccmDemandSignalDeliveryId()
        {
            InvokeInstanceVoidMethod(new System.Type[]{}, new object[]{});
        }

        [JsiiMethod(name: "resetOccmDemandSignalId")]
        public virtual void ResetOccmDemandSignalId()
        {
            InvokeInstanceVoidMethod(new System.Type[]{}, new object[]{});
        }

        [JsiiMethod(name: "resetOccmDemandSignalItemId")]
        public virtual void ResetOccmDemandSignalItemId()
        {
            InvokeInstanceVoidMethod(new System.Type[]{}, new object[]{});
        }

        [JsiiMethod(name: "resetTimeAvailableFrom")]
        public virtual void ResetTimeAvailableFrom()
        {
            InvokeInstanceVoidMethod(new System.Type[]{}, new object[]{});
        }

        [JsiiMethod(name: "resetTimeAvailableTo")]
        public virtual void ResetTimeAvailableTo()
        {
            InvokeInstanceVoidMethod(new System.Type[]{}, new object[]{});
        }

        [JsiiMethod(name: "resetTimeExpiresFrom")]
        public virtual void ResetTimeExpiresFrom()
        {
            InvokeInstanceVoidMethod(new System.Type[]{}, new object[]{});
        }

        [JsiiMethod(name: "resetTimeExpiresTo")]
        public virtual void ResetTimeExpiresTo()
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
        = GetStaticProperty<string>(typeof(oci.DataOciCapacityManagementOccmDemandSignalDeliveryHoldingAvailabilities.DataOciCapacityManagementOccmDemandSignalDeliveryHoldingAvailabilities))!;

        [JsiiProperty(name: "filter", typeJson: "{\"fqn\":\"oci.dataOciCapacityManagementOccmDemandSignalDeliveryHoldingAvailabilities.DataOciCapacityManagementOccmDemandSignalDeliveryHoldingAvailabilitiesFilterList\"}")]
        public virtual oci.DataOciCapacityManagementOccmDemandSignalDeliveryHoldingAvailabilities.DataOciCapacityManagementOccmDemandSignalDeliveryHoldingAvailabilitiesFilterList Filter
        {
            get => GetInstanceProperty<oci.DataOciCapacityManagementOccmDemandSignalDeliveryHoldingAvailabilities.DataOciCapacityManagementOccmDemandSignalDeliveryHoldingAvailabilitiesFilterList>()!;
        }

        [JsiiProperty(name: "occmDemandSignalDeliveryHoldingAvailabilityCollection", typeJson: "{\"fqn\":\"oci.dataOciCapacityManagementOccmDemandSignalDeliveryHoldingAvailabilities.DataOciCapacityManagementOccmDemandSignalDeliveryHoldingAvailabilitiesOccmDemandSignalDeliveryHoldingAvailabilityCollectionList\"}")]
        public virtual oci.DataOciCapacityManagementOccmDemandSignalDeliveryHoldingAvailabilities.DataOciCapacityManagementOccmDemandSignalDeliveryHoldingAvailabilitiesOccmDemandSignalDeliveryHoldingAvailabilityCollectionList OccmDemandSignalDeliveryHoldingAvailabilityCollection
        {
            get => GetInstanceProperty<oci.DataOciCapacityManagementOccmDemandSignalDeliveryHoldingAvailabilities.DataOciCapacityManagementOccmDemandSignalDeliveryHoldingAvailabilitiesOccmDemandSignalDeliveryHoldingAvailabilityCollectionList>()!;
        }

        [JsiiOptional]
        [JsiiProperty(name: "compartmentIdInput", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
        public virtual string? CompartmentIdInput
        {
            get => GetInstanceProperty<string?>();
        }

        /// <remarks>
        /// <para>Type union: either <see cref="Io.Cdktn.IResolvable" /> or (<see cref="oci.DataOciCapacityManagementOccmDemandSignalDeliveryHoldingAvailabilities.IDataOciCapacityManagementOccmDemandSignalDeliveryHoldingAvailabilitiesFilter" />)[]</para>
        /// </remarks>
        [JsiiOptional]
        [JsiiProperty(name: "filterInput", typeJson: "{\"union\":{\"types\":[{\"fqn\":\"cdktn.IResolvable\"},{\"collection\":{\"elementtype\":{\"fqn\":\"oci.dataOciCapacityManagementOccmDemandSignalDeliveryHoldingAvailabilities.DataOciCapacityManagementOccmDemandSignalDeliveryHoldingAvailabilitiesFilter\"},\"kind\":\"array\"}}]}}", isOptional: true)]
        public virtual object? FilterInput
        {
            get => GetInstanceProperty<object?>();
        }

        [JsiiOptional]
        [JsiiProperty(name: "idInput", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
        public virtual string? IdInput
        {
            get => GetInstanceProperty<string?>();
        }

        [JsiiOptional]
        [JsiiProperty(name: "occmDemandSignalDeliveryIdInput", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
        public virtual string? OccmDemandSignalDeliveryIdInput
        {
            get => GetInstanceProperty<string?>();
        }

        [JsiiOptional]
        [JsiiProperty(name: "occmDemandSignalIdInput", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
        public virtual string? OccmDemandSignalIdInput
        {
            get => GetInstanceProperty<string?>();
        }

        [JsiiOptional]
        [JsiiProperty(name: "occmDemandSignalItemIdInput", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
        public virtual string? OccmDemandSignalItemIdInput
        {
            get => GetInstanceProperty<string?>();
        }

        [JsiiOptional]
        [JsiiProperty(name: "timeAvailableFromInput", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
        public virtual string? TimeAvailableFromInput
        {
            get => GetInstanceProperty<string?>();
        }

        [JsiiOptional]
        [JsiiProperty(name: "timeAvailableToInput", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
        public virtual string? TimeAvailableToInput
        {
            get => GetInstanceProperty<string?>();
        }

        [JsiiOptional]
        [JsiiProperty(name: "timeExpiresFromInput", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
        public virtual string? TimeExpiresFromInput
        {
            get => GetInstanceProperty<string?>();
        }

        [JsiiOptional]
        [JsiiProperty(name: "timeExpiresToInput", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
        public virtual string? TimeExpiresToInput
        {
            get => GetInstanceProperty<string?>();
        }

        [JsiiProperty(name: "compartmentId", typeJson: "{\"primitive\":\"string\"}")]
        public virtual string CompartmentId
        {
            get => GetInstanceProperty<string>()!;
            set => SetInstanceProperty(value);
        }

        [JsiiProperty(name: "id", typeJson: "{\"primitive\":\"string\"}")]
        public virtual string Id
        {
            get => GetInstanceProperty<string>()!;
            set => SetInstanceProperty(value);
        }

        [JsiiProperty(name: "occmDemandSignalDeliveryId", typeJson: "{\"primitive\":\"string\"}")]
        public virtual string OccmDemandSignalDeliveryId
        {
            get => GetInstanceProperty<string>()!;
            set => SetInstanceProperty(value);
        }

        [JsiiProperty(name: "occmDemandSignalId", typeJson: "{\"primitive\":\"string\"}")]
        public virtual string OccmDemandSignalId
        {
            get => GetInstanceProperty<string>()!;
            set => SetInstanceProperty(value);
        }

        [JsiiProperty(name: "occmDemandSignalItemId", typeJson: "{\"primitive\":\"string\"}")]
        public virtual string OccmDemandSignalItemId
        {
            get => GetInstanceProperty<string>()!;
            set => SetInstanceProperty(value);
        }

        [JsiiProperty(name: "timeAvailableFrom", typeJson: "{\"primitive\":\"string\"}")]
        public virtual string TimeAvailableFrom
        {
            get => GetInstanceProperty<string>()!;
            set => SetInstanceProperty(value);
        }

        [JsiiProperty(name: "timeAvailableTo", typeJson: "{\"primitive\":\"string\"}")]
        public virtual string TimeAvailableTo
        {
            get => GetInstanceProperty<string>()!;
            set => SetInstanceProperty(value);
        }

        [JsiiProperty(name: "timeExpiresFrom", typeJson: "{\"primitive\":\"string\"}")]
        public virtual string TimeExpiresFrom
        {
            get => GetInstanceProperty<string>()!;
            set => SetInstanceProperty(value);
        }

        [JsiiProperty(name: "timeExpiresTo", typeJson: "{\"primitive\":\"string\"}")]
        public virtual string TimeExpiresTo
        {
            get => GetInstanceProperty<string>()!;
            set => SetInstanceProperty(value);
        }
    }
}
