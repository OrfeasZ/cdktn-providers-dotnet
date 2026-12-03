using Amazon.JSII.Runtime.Deputy;

#pragma warning disable CS0672,CS0809,CS1591

namespace azurerm.SynapseLinkedService
{
    [JsiiInterface(nativeType: typeof(ISynapseLinkedServiceConfig), fullyQualifiedName: "azurerm.synapseLinkedService.SynapseLinkedServiceConfig")]
    public interface ISynapseLinkedServiceConfig : Io.Cdktn.ITerraformMetaArguments
    {
        /// <summary>The name which should be used for this Synapse Linked Service.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/synapse_linked_service#name SynapseLinkedService#name}
        /// </remarks>
        [JsiiProperty(name: "name", typeJson: "{\"primitive\":\"string\"}")]
        string Name
        {
            get;
        }

        /// <summary>The Synapse Workspace ID in which to associate the Linked Service with.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/synapse_linked_service#synapse_workspace_id SynapseLinkedService#synapse_workspace_id}
        /// </remarks>
        [JsiiProperty(name: "synapseWorkspaceId", typeJson: "{\"primitive\":\"string\"}")]
        string SynapseWorkspaceId
        {
            get;
        }

        /// <summary>The type of data stores that will be connected to Synapse.</summary>
        /// <remarks>
        /// <c>AzureBlobFS</c>, <c>AzureBlobStorage</c>, <c>AzureDataExplorer</c>, <c>AzureDataLakeAnalytics</c>, <c>AzureDataLakeStore</c>, <c>AzureDatabricks</c>, <c>AzureDatabricksDeltaLake</c>, <c>AzureFileStorage</c>, <c>AzureFunction</c>, <c>AzureKeyVault</c>, <c>AzureML</c>, <c>AzureMLService</c>, <c>AzureMariaDB</c>, <c>AzureMySql</c>, <c>AzurePostgreSql</c>, <c>AzureSqlDW</c>, <c>AzureSqlDatabase</c>, <c>AzureSqlMI</c>, <c>AzureSearch</c>, <c>AzureStorage</c>, <c>AzureTableStorage</c>, <c>Cassandra</c>, <c>CommonDataServiceForApps</c>, <c>Concur</c>, <c>CosmosDb</c>, <c>CosmosDbMongoDbApi</c>, <c>Couchbase</c>, <c>CustomDataSource</c>, <c>Db2</c>, <c>Drill</c>, <c>Dynamics</c>, <c>DynamicsAX</c>, <c>DynamicsCrm</c>, <c>Eloqua</c>, <c>FileServer</c>, <c>FtpServer</c>, <c>GoogleAdWords</c>, <c>GoogleBigQuery</c>, <c>GoogleCloudStorage</c>, <c>Greenplum</c>, <c>HBase</c>, <c>HDInsight</c>, <c>HDInsightOnDemand</c>, <c>HttpServer</c>, <c>Hdfs</c>, <c>Hive</c>, <c>Hubspot</c>, <c>Impala</c>, <c>Informix</c>, <c>Jira</c>, <c>LinkedService</c>, <c>Magento</c>, <c>MariaDB</c>, <c>Marketo</c>, <c>MicrosoftAccess</c>, <c>MongoDb</c>, <c>MongoDbAtlas</c>, <c>MongoDbV2</c>, <c>MySql</c>, <c>Netezza</c>, <c>OData</c>, <c>Odbc</c>, <c>Office365</c>, <c>Oracle</c>, <c>OracleServiceCloud</c>, <c>Paypal</c>, <c>Phoenix</c>, <c>PostgreSql</c>, <c>Presto</c>, <c>QuickBooks</c>, <c>Responsys</c>, <c>RestService</c>, <c>SqlServer</c>, <c>Salesforce</c>, <c>SalesforceMarketingCloud</c>, <c>SalesforceServiceCloud</c>, <c>SapBW</c>, <c>SapCloudForCustomer</c>, <c>SapEcc</c>, <c>SapHana</c>, <c>SapOpenHub</c>, <c>SapTable</c>, <c>ServiceNow</c>, <c>Sftp</c>, <c>SharePointOnlineList</c>, <c>Shopify</c>, <c>Snowflake</c>, <c>Spark</c>, <c>Square</c>, <c>Sybase</c>, <c>Teradata</c>, <c>Vertica</c>, <c>Web</c>, <c>Xero</c>, <c>Zoho</c>.
        ///
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/synapse_linked_service#type SynapseLinkedService#type}
        /// </remarks>
        [JsiiProperty(name: "type", typeJson: "{\"primitive\":\"string\"}")]
        string Type
        {
            get;
        }

        /// <summary>A JSON object that contains the properties of the Synapse Linked Service.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/synapse_linked_service#type_properties_json SynapseLinkedService#type_properties_json}
        /// </remarks>
        [JsiiProperty(name: "typePropertiesJson", typeJson: "{\"primitive\":\"string\"}")]
        string TypePropertiesJson
        {
            get;
        }

        /// <summary>A map of additional properties to associate with the Synapse Linked Service.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/synapse_linked_service#additional_properties SynapseLinkedService#additional_properties}
        /// </remarks>
        [JsiiProperty(name: "additionalProperties", typeJson: "{\"collection\":{\"elementtype\":{\"primitive\":\"string\"},\"kind\":\"map\"}}", isOptional: true)]
        [Amazon.JSII.Runtime.Deputy.JsiiOptional]
        System.Collections.Generic.IDictionary<string, string>? AdditionalProperties
        {
            get
            {
                return null;
            }
        }

        /// <summary>List of tags that can be used for describing the Synapse Linked Service.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/synapse_linked_service#annotations SynapseLinkedService#annotations}
        /// </remarks>
        [JsiiProperty(name: "annotations", typeJson: "{\"collection\":{\"elementtype\":{\"primitive\":\"string\"},\"kind\":\"array\"}}", isOptional: true)]
        [Amazon.JSII.Runtime.Deputy.JsiiOptional]
        string[]? Annotations
        {
            get
            {
                return null;
            }
        }

        /// <summary>The description for the Synapse Linked Service.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/synapse_linked_service#description SynapseLinkedService#description}
        /// </remarks>
        [JsiiProperty(name: "description", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
        [Amazon.JSII.Runtime.Deputy.JsiiOptional]
        string? Description
        {
            get
            {
                return null;
            }
        }

        /// <summary>Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/synapse_linked_service#id SynapseLinkedService#id}.</summary>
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

        /// <summary>integration_runtime block.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/synapse_linked_service#integration_runtime SynapseLinkedService#integration_runtime}
        /// </remarks>
        [JsiiProperty(name: "integrationRuntime", typeJson: "{\"fqn\":\"azurerm.synapseLinkedService.SynapseLinkedServiceIntegrationRuntime\"}", isOptional: true)]
        [Amazon.JSII.Runtime.Deputy.JsiiOptional]
        azurerm.SynapseLinkedService.ISynapseLinkedServiceIntegrationRuntime? IntegrationRuntime
        {
            get
            {
                return null;
            }
        }

        /// <summary>A map of parameters to associate with the Synapse Linked Service.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/synapse_linked_service#parameters SynapseLinkedService#parameters}
        /// </remarks>
        [JsiiProperty(name: "parameters", typeJson: "{\"collection\":{\"elementtype\":{\"primitive\":\"string\"},\"kind\":\"map\"}}", isOptional: true)]
        [Amazon.JSII.Runtime.Deputy.JsiiOptional]
        System.Collections.Generic.IDictionary<string, string>? Parameters
        {
            get
            {
                return null;
            }
        }

        /// <summary>timeouts block.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/synapse_linked_service#timeouts SynapseLinkedService#timeouts}
        /// </remarks>
        [JsiiProperty(name: "timeouts", typeJson: "{\"fqn\":\"azurerm.synapseLinkedService.SynapseLinkedServiceTimeouts\"}", isOptional: true)]
        [Amazon.JSII.Runtime.Deputy.JsiiOptional]
        azurerm.SynapseLinkedService.ISynapseLinkedServiceTimeouts? Timeouts
        {
            get
            {
                return null;
            }
        }

        [JsiiTypeProxy(nativeType: typeof(ISynapseLinkedServiceConfig), fullyQualifiedName: "azurerm.synapseLinkedService.SynapseLinkedServiceConfig")]
        internal sealed class _Proxy : DeputyBase, azurerm.SynapseLinkedService.ISynapseLinkedServiceConfig
        {
            private _Proxy(ByRefValue reference): base(reference)
            {
            }

            /// <summary>The name which should be used for this Synapse Linked Service.</summary>
            /// <remarks>
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/synapse_linked_service#name SynapseLinkedService#name}
            /// </remarks>
            [JsiiProperty(name: "name", typeJson: "{\"primitive\":\"string\"}")]
            public string Name
            {
                get => GetInstanceProperty<string>()!;
            }

            /// <summary>The Synapse Workspace ID in which to associate the Linked Service with.</summary>
            /// <remarks>
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/synapse_linked_service#synapse_workspace_id SynapseLinkedService#synapse_workspace_id}
            /// </remarks>
            [JsiiProperty(name: "synapseWorkspaceId", typeJson: "{\"primitive\":\"string\"}")]
            public string SynapseWorkspaceId
            {
                get => GetInstanceProperty<string>()!;
            }

            /// <summary>The type of data stores that will be connected to Synapse.</summary>
            /// <remarks>
            /// <c>AzureBlobFS</c>, <c>AzureBlobStorage</c>, <c>AzureDataExplorer</c>, <c>AzureDataLakeAnalytics</c>, <c>AzureDataLakeStore</c>, <c>AzureDatabricks</c>, <c>AzureDatabricksDeltaLake</c>, <c>AzureFileStorage</c>, <c>AzureFunction</c>, <c>AzureKeyVault</c>, <c>AzureML</c>, <c>AzureMLService</c>, <c>AzureMariaDB</c>, <c>AzureMySql</c>, <c>AzurePostgreSql</c>, <c>AzureSqlDW</c>, <c>AzureSqlDatabase</c>, <c>AzureSqlMI</c>, <c>AzureSearch</c>, <c>AzureStorage</c>, <c>AzureTableStorage</c>, <c>Cassandra</c>, <c>CommonDataServiceForApps</c>, <c>Concur</c>, <c>CosmosDb</c>, <c>CosmosDbMongoDbApi</c>, <c>Couchbase</c>, <c>CustomDataSource</c>, <c>Db2</c>, <c>Drill</c>, <c>Dynamics</c>, <c>DynamicsAX</c>, <c>DynamicsCrm</c>, <c>Eloqua</c>, <c>FileServer</c>, <c>FtpServer</c>, <c>GoogleAdWords</c>, <c>GoogleBigQuery</c>, <c>GoogleCloudStorage</c>, <c>Greenplum</c>, <c>HBase</c>, <c>HDInsight</c>, <c>HDInsightOnDemand</c>, <c>HttpServer</c>, <c>Hdfs</c>, <c>Hive</c>, <c>Hubspot</c>, <c>Impala</c>, <c>Informix</c>, <c>Jira</c>, <c>LinkedService</c>, <c>Magento</c>, <c>MariaDB</c>, <c>Marketo</c>, <c>MicrosoftAccess</c>, <c>MongoDb</c>, <c>MongoDbAtlas</c>, <c>MongoDbV2</c>, <c>MySql</c>, <c>Netezza</c>, <c>OData</c>, <c>Odbc</c>, <c>Office365</c>, <c>Oracle</c>, <c>OracleServiceCloud</c>, <c>Paypal</c>, <c>Phoenix</c>, <c>PostgreSql</c>, <c>Presto</c>, <c>QuickBooks</c>, <c>Responsys</c>, <c>RestService</c>, <c>SqlServer</c>, <c>Salesforce</c>, <c>SalesforceMarketingCloud</c>, <c>SalesforceServiceCloud</c>, <c>SapBW</c>, <c>SapCloudForCustomer</c>, <c>SapEcc</c>, <c>SapHana</c>, <c>SapOpenHub</c>, <c>SapTable</c>, <c>ServiceNow</c>, <c>Sftp</c>, <c>SharePointOnlineList</c>, <c>Shopify</c>, <c>Snowflake</c>, <c>Spark</c>, <c>Square</c>, <c>Sybase</c>, <c>Teradata</c>, <c>Vertica</c>, <c>Web</c>, <c>Xero</c>, <c>Zoho</c>.
            ///
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/synapse_linked_service#type SynapseLinkedService#type}
            /// </remarks>
            [JsiiProperty(name: "type", typeJson: "{\"primitive\":\"string\"}")]
            public string Type
            {
                get => GetInstanceProperty<string>()!;
            }

            /// <summary>A JSON object that contains the properties of the Synapse Linked Service.</summary>
            /// <remarks>
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/synapse_linked_service#type_properties_json SynapseLinkedService#type_properties_json}
            /// </remarks>
            [JsiiProperty(name: "typePropertiesJson", typeJson: "{\"primitive\":\"string\"}")]
            public string TypePropertiesJson
            {
                get => GetInstanceProperty<string>()!;
            }

            /// <summary>A map of additional properties to associate with the Synapse Linked Service.</summary>
            /// <remarks>
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/synapse_linked_service#additional_properties SynapseLinkedService#additional_properties}
            /// </remarks>
            [JsiiOptional]
            [JsiiProperty(name: "additionalProperties", typeJson: "{\"collection\":{\"elementtype\":{\"primitive\":\"string\"},\"kind\":\"map\"}}", isOptional: true)]
            public System.Collections.Generic.IDictionary<string, string>? AdditionalProperties
            {
                get => GetInstanceProperty<System.Collections.Generic.IDictionary<string, string>?>();
            }

            /// <summary>List of tags that can be used for describing the Synapse Linked Service.</summary>
            /// <remarks>
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/synapse_linked_service#annotations SynapseLinkedService#annotations}
            /// </remarks>
            [JsiiOptional]
            [JsiiProperty(name: "annotations", typeJson: "{\"collection\":{\"elementtype\":{\"primitive\":\"string\"},\"kind\":\"array\"}}", isOptional: true)]
            public string[]? Annotations
            {
                get => GetInstanceProperty<string[]?>();
            }

            /// <summary>The description for the Synapse Linked Service.</summary>
            /// <remarks>
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/synapse_linked_service#description SynapseLinkedService#description}
            /// </remarks>
            [JsiiOptional]
            [JsiiProperty(name: "description", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
            public string? Description
            {
                get => GetInstanceProperty<string?>();
            }

            /// <summary>Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/synapse_linked_service#id SynapseLinkedService#id}.</summary>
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

            /// <summary>integration_runtime block.</summary>
            /// <remarks>
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/synapse_linked_service#integration_runtime SynapseLinkedService#integration_runtime}
            /// </remarks>
            [JsiiOptional]
            [JsiiProperty(name: "integrationRuntime", typeJson: "{\"fqn\":\"azurerm.synapseLinkedService.SynapseLinkedServiceIntegrationRuntime\"}", isOptional: true)]
            public azurerm.SynapseLinkedService.ISynapseLinkedServiceIntegrationRuntime? IntegrationRuntime
            {
                get => GetInstanceProperty<azurerm.SynapseLinkedService.ISynapseLinkedServiceIntegrationRuntime?>();
            }

            /// <summary>A map of parameters to associate with the Synapse Linked Service.</summary>
            /// <remarks>
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/synapse_linked_service#parameters SynapseLinkedService#parameters}
            /// </remarks>
            [JsiiOptional]
            [JsiiProperty(name: "parameters", typeJson: "{\"collection\":{\"elementtype\":{\"primitive\":\"string\"},\"kind\":\"map\"}}", isOptional: true)]
            public System.Collections.Generic.IDictionary<string, string>? Parameters
            {
                get => GetInstanceProperty<System.Collections.Generic.IDictionary<string, string>?>();
            }

            /// <summary>timeouts block.</summary>
            /// <remarks>
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/synapse_linked_service#timeouts SynapseLinkedService#timeouts}
            /// </remarks>
            [JsiiOptional]
            [JsiiProperty(name: "timeouts", typeJson: "{\"fqn\":\"azurerm.synapseLinkedService.SynapseLinkedServiceTimeouts\"}", isOptional: true)]
            public azurerm.SynapseLinkedService.ISynapseLinkedServiceTimeouts? Timeouts
            {
                get => GetInstanceProperty<azurerm.SynapseLinkedService.ISynapseLinkedServiceTimeouts?>();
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
