using Amazon.JSII.Runtime.Deputy;

#pragma warning disable CS0672,CS0809,CS1591

namespace oci.DataOciCapacityManagementOccmDemandSignalDeliveryFulfillments
{
    [JsiiInterface(nativeType: typeof(IDataOciCapacityManagementOccmDemandSignalDeliveryFulfillmentsConfig), fullyQualifiedName: "oci.dataOciCapacityManagementOccmDemandSignalDeliveryFulfillments.DataOciCapacityManagementOccmDemandSignalDeliveryFulfillmentsConfig")]
    public interface IDataOciCapacityManagementOccmDemandSignalDeliveryFulfillmentsConfig : Io.Cdktn.ITerraformMetaArguments
    {
        /// <summary>Docs at Terraform Registry: {@link https://registry.terraform.io/providers/oracle/oci/10.0.0/docs/data-sources/capacity_management_occm_demand_signal_delivery_fulfillments#compartment_id DataOciCapacityManagementOccmDemandSignalDeliveryFulfillments#compartment_id}.</summary>
        [JsiiProperty(name: "compartmentId", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
        [Amazon.JSII.Runtime.Deputy.JsiiOptional]
        string? CompartmentId
        {
            get
            {
                return null;
            }
        }

        /// <summary>filter block.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/oracle/oci/10.0.0/docs/data-sources/capacity_management_occm_demand_signal_delivery_fulfillments#filter DataOciCapacityManagementOccmDemandSignalDeliveryFulfillments#filter}
        /// <para>Type union: either <see cref="Io.Cdktn.IResolvable" /> or (<see cref="oci.DataOciCapacityManagementOccmDemandSignalDeliveryFulfillments.IDataOciCapacityManagementOccmDemandSignalDeliveryFulfillmentsFilter" />)[]</para>
        /// </remarks>
        [JsiiProperty(name: "filter", typeJson: "{\"union\":{\"types\":[{\"fqn\":\"cdktn.IResolvable\"},{\"collection\":{\"elementtype\":{\"fqn\":\"oci.dataOciCapacityManagementOccmDemandSignalDeliveryFulfillments.DataOciCapacityManagementOccmDemandSignalDeliveryFulfillmentsFilter\"},\"kind\":\"array\"}}]}}", isOptional: true)]
        [Amazon.JSII.Runtime.Deputy.JsiiOptional]
        object? Filter
        {
            get
            {
                return null;
            }
        }

        /// <summary>Docs at Terraform Registry: {@link https://registry.terraform.io/providers/oracle/oci/10.0.0/docs/data-sources/capacity_management_occm_demand_signal_delivery_fulfillments#id DataOciCapacityManagementOccmDemandSignalDeliveryFulfillments#id}.</summary>
        /// <remarks>
        /// Please be aware that the id field is automatically added to all resources in Terraform providers using a Terraform provider SDK version below 2.
        /// If you experience problems setting this value it might not be settable. Please take a look at the provider documentation to ensure it should be settable.
        /// </remarks>
        [JsiiProperty(name: "id", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
        [Amazon.JSII.Runtime.Deputy.JsiiOptional]
        string? Id
        {
            get
            {
                return null;
            }
        }

        /// <summary>Docs at Terraform Registry: {@link https://registry.terraform.io/providers/oracle/oci/10.0.0/docs/data-sources/capacity_management_occm_demand_signal_delivery_fulfillments#occm_demand_signal_delivery_id DataOciCapacityManagementOccmDemandSignalDeliveryFulfillments#occm_demand_signal_delivery_id}.</summary>
        [JsiiProperty(name: "occmDemandSignalDeliveryId", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
        [Amazon.JSII.Runtime.Deputy.JsiiOptional]
        string? OccmDemandSignalDeliveryId
        {
            get
            {
                return null;
            }
        }

        /// <summary>Docs at Terraform Registry: {@link https://registry.terraform.io/providers/oracle/oci/10.0.0/docs/data-sources/capacity_management_occm_demand_signal_delivery_fulfillments#occm_demand_signal_id DataOciCapacityManagementOccmDemandSignalDeliveryFulfillments#occm_demand_signal_id}.</summary>
        [JsiiProperty(name: "occmDemandSignalId", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
        [Amazon.JSII.Runtime.Deputy.JsiiOptional]
        string? OccmDemandSignalId
        {
            get
            {
                return null;
            }
        }

        /// <summary>Docs at Terraform Registry: {@link https://registry.terraform.io/providers/oracle/oci/10.0.0/docs/data-sources/capacity_management_occm_demand_signal_delivery_fulfillments#occm_demand_signal_item_id DataOciCapacityManagementOccmDemandSignalDeliveryFulfillments#occm_demand_signal_item_id}.</summary>
        [JsiiProperty(name: "occmDemandSignalItemId", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
        [Amazon.JSII.Runtime.Deputy.JsiiOptional]
        string? OccmDemandSignalItemId
        {
            get
            {
                return null;
            }
        }

        /// <summary>Docs at Terraform Registry: {@link https://registry.terraform.io/providers/oracle/oci/10.0.0/docs/data-sources/capacity_management_occm_demand_signal_delivery_fulfillments#oci_committed_date_from DataOciCapacityManagementOccmDemandSignalDeliveryFulfillments#oci_committed_date_from}.</summary>
        [JsiiProperty(name: "ociCommittedDateFrom", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
        [Amazon.JSII.Runtime.Deputy.JsiiOptional]
        string? OciCommittedDateFrom
        {
            get
            {
                return null;
            }
        }

        /// <summary>Docs at Terraform Registry: {@link https://registry.terraform.io/providers/oracle/oci/10.0.0/docs/data-sources/capacity_management_occm_demand_signal_delivery_fulfillments#oci_committed_date_to DataOciCapacityManagementOccmDemandSignalDeliveryFulfillments#oci_committed_date_to}.</summary>
        [JsiiProperty(name: "ociCommittedDateTo", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
        [Amazon.JSII.Runtime.Deputy.JsiiOptional]
        string? OciCommittedDateTo
        {
            get
            {
                return null;
            }
        }

        /// <summary>Docs at Terraform Registry: {@link https://registry.terraform.io/providers/oracle/oci/10.0.0/docs/data-sources/capacity_management_occm_demand_signal_delivery_fulfillments#status DataOciCapacityManagementOccmDemandSignalDeliveryFulfillments#status}.</summary>
        [JsiiProperty(name: "status", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
        [Amazon.JSII.Runtime.Deputy.JsiiOptional]
        string? Status
        {
            get
            {
                return null;
            }
        }

        [JsiiTypeProxy(nativeType: typeof(IDataOciCapacityManagementOccmDemandSignalDeliveryFulfillmentsConfig), fullyQualifiedName: "oci.dataOciCapacityManagementOccmDemandSignalDeliveryFulfillments.DataOciCapacityManagementOccmDemandSignalDeliveryFulfillmentsConfig")]
        internal sealed class _Proxy : DeputyBase, oci.DataOciCapacityManagementOccmDemandSignalDeliveryFulfillments.IDataOciCapacityManagementOccmDemandSignalDeliveryFulfillmentsConfig
        {
            private _Proxy(ByRefValue reference): base(reference)
            {
            }

            /// <summary>Docs at Terraform Registry: {@link https://registry.terraform.io/providers/oracle/oci/10.0.0/docs/data-sources/capacity_management_occm_demand_signal_delivery_fulfillments#compartment_id DataOciCapacityManagementOccmDemandSignalDeliveryFulfillments#compartment_id}.</summary>
            [JsiiOptional]
            [JsiiProperty(name: "compartmentId", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
            public string? CompartmentId
            {
                get => GetInstanceProperty<string?>();
            }

            /// <summary>filter block.</summary>
            /// <remarks>
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/oracle/oci/10.0.0/docs/data-sources/capacity_management_occm_demand_signal_delivery_fulfillments#filter DataOciCapacityManagementOccmDemandSignalDeliveryFulfillments#filter}
            /// <para>Type union: either <see cref="Io.Cdktn.IResolvable" /> or (<see cref="oci.DataOciCapacityManagementOccmDemandSignalDeliveryFulfillments.IDataOciCapacityManagementOccmDemandSignalDeliveryFulfillmentsFilter" />)[]</para>
            /// </remarks>
            [JsiiOptional]
            [JsiiProperty(name: "filter", typeJson: "{\"union\":{\"types\":[{\"fqn\":\"cdktn.IResolvable\"},{\"collection\":{\"elementtype\":{\"fqn\":\"oci.dataOciCapacityManagementOccmDemandSignalDeliveryFulfillments.DataOciCapacityManagementOccmDemandSignalDeliveryFulfillmentsFilter\"},\"kind\":\"array\"}}]}}", isOptional: true)]
            public object? Filter
            {
                get => GetInstanceProperty<object?>();
            }

            /// <summary>Docs at Terraform Registry: {@link https://registry.terraform.io/providers/oracle/oci/10.0.0/docs/data-sources/capacity_management_occm_demand_signal_delivery_fulfillments#id DataOciCapacityManagementOccmDemandSignalDeliveryFulfillments#id}.</summary>
            /// <remarks>
            /// Please be aware that the id field is automatically added to all resources in Terraform providers using a Terraform provider SDK version below 2.
            /// If you experience problems setting this value it might not be settable. Please take a look at the provider documentation to ensure it should be settable.
            /// </remarks>
            [JsiiOptional]
            [JsiiProperty(name: "id", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
            public string? Id
            {
                get => GetInstanceProperty<string?>();
            }

            /// <summary>Docs at Terraform Registry: {@link https://registry.terraform.io/providers/oracle/oci/10.0.0/docs/data-sources/capacity_management_occm_demand_signal_delivery_fulfillments#occm_demand_signal_delivery_id DataOciCapacityManagementOccmDemandSignalDeliveryFulfillments#occm_demand_signal_delivery_id}.</summary>
            [JsiiOptional]
            [JsiiProperty(name: "occmDemandSignalDeliveryId", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
            public string? OccmDemandSignalDeliveryId
            {
                get => GetInstanceProperty<string?>();
            }

            /// <summary>Docs at Terraform Registry: {@link https://registry.terraform.io/providers/oracle/oci/10.0.0/docs/data-sources/capacity_management_occm_demand_signal_delivery_fulfillments#occm_demand_signal_id DataOciCapacityManagementOccmDemandSignalDeliveryFulfillments#occm_demand_signal_id}.</summary>
            [JsiiOptional]
            [JsiiProperty(name: "occmDemandSignalId", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
            public string? OccmDemandSignalId
            {
                get => GetInstanceProperty<string?>();
            }

            /// <summary>Docs at Terraform Registry: {@link https://registry.terraform.io/providers/oracle/oci/10.0.0/docs/data-sources/capacity_management_occm_demand_signal_delivery_fulfillments#occm_demand_signal_item_id DataOciCapacityManagementOccmDemandSignalDeliveryFulfillments#occm_demand_signal_item_id}.</summary>
            [JsiiOptional]
            [JsiiProperty(name: "occmDemandSignalItemId", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
            public string? OccmDemandSignalItemId
            {
                get => GetInstanceProperty<string?>();
            }

            /// <summary>Docs at Terraform Registry: {@link https://registry.terraform.io/providers/oracle/oci/10.0.0/docs/data-sources/capacity_management_occm_demand_signal_delivery_fulfillments#oci_committed_date_from DataOciCapacityManagementOccmDemandSignalDeliveryFulfillments#oci_committed_date_from}.</summary>
            [JsiiOptional]
            [JsiiProperty(name: "ociCommittedDateFrom", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
            public string? OciCommittedDateFrom
            {
                get => GetInstanceProperty<string?>();
            }

            /// <summary>Docs at Terraform Registry: {@link https://registry.terraform.io/providers/oracle/oci/10.0.0/docs/data-sources/capacity_management_occm_demand_signal_delivery_fulfillments#oci_committed_date_to DataOciCapacityManagementOccmDemandSignalDeliveryFulfillments#oci_committed_date_to}.</summary>
            [JsiiOptional]
            [JsiiProperty(name: "ociCommittedDateTo", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
            public string? OciCommittedDateTo
            {
                get => GetInstanceProperty<string?>();
            }

            /// <summary>Docs at Terraform Registry: {@link https://registry.terraform.io/providers/oracle/oci/10.0.0/docs/data-sources/capacity_management_occm_demand_signal_delivery_fulfillments#status DataOciCapacityManagementOccmDemandSignalDeliveryFulfillments#status}.</summary>
            [JsiiOptional]
            [JsiiProperty(name: "status", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
            public string? Status
            {
                get => GetInstanceProperty<string?>();
            }

            /// <remarks>
            /// <strong>Stability</strong>: Experimental
            /// <para>Type union: either <see cref="Io.Cdktn.ISSHProvisionerConnection" /> or <see cref="Io.Cdktn.IWinrmProvisionerConnection" /></para>
            /// </remarks>
            [JsiiOptional]
            [JsiiProperty(name: "connection", typeJson: "{\"union\":{\"types\":[{\"fqn\":\"cdktn.SSHProvisionerConnection\"},{\"fqn\":\"cdktn.WinrmProvisionerConnection\"}]}}", isOptional: true)]
            public object? Connection
            {
                get => GetInstanceProperty<object?>();
            }

            /// <remarks>
            /// <strong>Stability</strong>: Experimental
            /// <para>Type union: either double or <see cref="Io.Cdktn.TerraformCount" /></para>
            /// </remarks>
            [JsiiOptional]
            [JsiiProperty(name: "count", typeJson: "{\"union\":{\"types\":[{\"primitive\":\"number\"},{\"fqn\":\"cdktn.TerraformCount\"}]}}", isOptional: true)]
            public object? Count
            {
                get => GetInstanceProperty<object?>();
            }

            /// <remarks>
            /// <strong>Stability</strong>: Experimental
            /// </remarks>
            [JsiiOptional]
            [JsiiProperty(name: "dependsOn", typeJson: "{\"collection\":{\"elementtype\":{\"fqn\":\"cdktn.ITerraformDependable\"},\"kind\":\"array\"}}", isOptional: true)]
            public Io.Cdktn.ITerraformDependable[]? DependsOn
            {
                get => GetInstanceProperty<Io.Cdktn.ITerraformDependable[]?>();
            }

            /// <remarks>
            /// <strong>Stability</strong>: Experimental
            /// </remarks>
            [JsiiOptional]
            [JsiiProperty(name: "forEach", typeJson: "{\"fqn\":\"cdktn.ITerraformIterator\"}", isOptional: true)]
            public Io.Cdktn.ITerraformIterator? ForEach
            {
                get => GetInstanceProperty<Io.Cdktn.ITerraformIterator?>();
            }

            /// <remarks>
            /// <strong>Stability</strong>: Experimental
            /// </remarks>
            [JsiiOptional]
            [JsiiProperty(name: "lifecycle", typeJson: "{\"fqn\":\"cdktn.TerraformResourceLifecycle\"}", isOptional: true)]
            public Io.Cdktn.ITerraformResourceLifecycle? Lifecycle
            {
                get => GetInstanceProperty<Io.Cdktn.ITerraformResourceLifecycle?>();
            }

            /// <remarks>
            /// <strong>Stability</strong>: Experimental
            /// </remarks>
            [JsiiOptional]
            [JsiiProperty(name: "provider", typeJson: "{\"fqn\":\"cdktn.TerraformProvider\"}", isOptional: true)]
            public Io.Cdktn.TerraformProvider? Provider
            {
                get => GetInstanceProperty<Io.Cdktn.TerraformProvider?>();
            }

            /// <remarks>
            /// <strong>Stability</strong>: Experimental
            /// <para>Type union: (either <see cref="Io.Cdktn.IFileProvisioner" /> or <see cref="Io.Cdktn.ILocalExecProvisioner" /> or <see cref="Io.Cdktn.IRemoteExecProvisioner" />)[]</para>
            /// </remarks>
            [JsiiOptional]
            [JsiiProperty(name: "provisioners", typeJson: "{\"collection\":{\"elementtype\":{\"union\":{\"types\":[{\"fqn\":\"cdktn.FileProvisioner\"},{\"fqn\":\"cdktn.LocalExecProvisioner\"},{\"fqn\":\"cdktn.RemoteExecProvisioner\"}]}},\"kind\":\"array\"}}", isOptional: true)]
            public object[]? Provisioners
            {
                get => GetInstanceProperty<object[]?>();
            }
        }
    }
}
