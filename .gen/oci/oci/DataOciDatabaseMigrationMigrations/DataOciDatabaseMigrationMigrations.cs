using Amazon.JSII.Runtime.Deputy;

#pragma warning disable CS0672,CS0809,CS1591

namespace oci.DataOciDatabaseMigrationMigrations
{
    /// <summary>Represents a {@link https://registry.terraform.io/providers/oracle/oci/9.16.0/docs/data-sources/database_migration_migrations oci_database_migration_migrations}.</summary>
    [JsiiClass(nativeType: typeof(oci.DataOciDatabaseMigrationMigrations.DataOciDatabaseMigrationMigrations), fullyQualifiedName: "oci.dataOciDatabaseMigrationMigrations.DataOciDatabaseMigrationMigrations", parametersJson: "[{\"docs\":{\"summary\":\"The scope in which to define this construct.\"},\"name\":\"scope\",\"type\":{\"fqn\":\"constructs.Construct\"}},{\"docs\":{\"remarks\":\"Must be unique amongst siblings in the same scope\",\"summary\":\"The scoped construct ID.\"},\"name\":\"id\",\"type\":{\"primitive\":\"string\"}},{\"name\":\"config\",\"type\":{\"fqn\":\"oci.dataOciDatabaseMigrationMigrations.DataOciDatabaseMigrationMigrationsConfig\"}}]")]
    public class DataOciDatabaseMigrationMigrations : Io.Cdktn.TerraformDataSource
    {
        /// <summary>Create a new {@link https://registry.terraform.io/providers/oracle/oci/9.16.0/docs/data-sources/database_migration_migrations oci_database_migration_migrations} Data Source.</summary>
        /// <param name="scope">The scope in which to define this construct.</param>
        /// <param name="id">The scoped construct ID.</param>
        public DataOciDatabaseMigrationMigrations(Constructs.Construct scope, string id, oci.DataOciDatabaseMigrationMigrations.IDataOciDatabaseMigrationMigrationsConfig config): base(_MakeDeputyProps(scope, id, config))
        {
        }

        [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
        private static DeputyProps _MakeDeputyProps(Constructs.Construct scope, string id, oci.DataOciDatabaseMigrationMigrations.IDataOciDatabaseMigrationMigrationsConfig config)
        {
            return new DeputyProps(new object?[]{scope, id, config});
        }

        /// <summary>Used by jsii to construct an instance of this class from a Javascript-owned object reference</summary>
        /// <param name="reference">The Javascript-owned object reference</param>
        [System.ComponentModel.EditorBrowsable(System.ComponentModel.EditorBrowsableState.Never)]
        protected DataOciDatabaseMigrationMigrations(ByRefValue reference): base(reference)
        {
        }

        /// <summary>Used by jsii to construct an instance of this class from DeputyProps</summary>
        /// <param name="props">The deputy props</param>
        [System.ComponentModel.EditorBrowsable(System.ComponentModel.EditorBrowsableState.Never)]
        protected DataOciDatabaseMigrationMigrations(DeputyProps props): base(props)
        {
        }

        /// <summary>Generates CDKTN code for importing a DataOciDatabaseMigrationMigrations resource upon running "cdktn plan &lt;stack-name&gt;".</summary>
        /// <param name="scope">The scope in which to define this construct.</param>
        /// <param name="importToId">The construct id used in the generated config for the DataOciDatabaseMigrationMigrations to import.</param>
        /// <param name="importFromId">The id of the existing DataOciDatabaseMigrationMigrations that should be imported.</param>
        /// <param name="provider">? Optional instance of the provider where the DataOciDatabaseMigrationMigrations to import is found.</param>
        [JsiiMethod(name: "generateConfigForImport", returnsJson: "{\"type\":{\"fqn\":\"cdktn.ImportableResource\"}}", parametersJson: "[{\"docs\":{\"summary\":\"The scope in which to define this construct.\"},\"name\":\"scope\",\"type\":{\"fqn\":\"constructs.Construct\"}},{\"docs\":{\"summary\":\"The construct id used in the generated config for the DataOciDatabaseMigrationMigrations to import.\"},\"name\":\"importToId\",\"type\":{\"primitive\":\"string\"}},{\"docs\":{\"remarks\":\"Refer to the {@link https://registry.terraform.io/providers/oracle/oci/9.16.0/docs/data-sources/database_migration_migrations#import import section} in the documentation of this resource for the id to use\",\"summary\":\"The id of the existing DataOciDatabaseMigrationMigrations that should be imported.\"},\"name\":\"importFromId\",\"type\":{\"primitive\":\"string\"}},{\"docs\":{\"summary\":\"? Optional instance of the provider where the DataOciDatabaseMigrationMigrations to import is found.\"},\"name\":\"provider\",\"optional\":true,\"type\":{\"fqn\":\"cdktn.TerraformProvider\"}}]")]
        public static Io.Cdktn.ImportableResource GenerateConfigForImport(Constructs.Construct scope, string importToId, string importFromId, Io.Cdktn.TerraformProvider? provider = null)
        {
            return InvokeStaticMethod<Io.Cdktn.ImportableResource>(typeof(oci.DataOciDatabaseMigrationMigrations.DataOciDatabaseMigrationMigrations), new System.Type[]{typeof(Constructs.Construct), typeof(string), typeof(string), typeof(Io.Cdktn.TerraformProvider)}, new object?[]{scope, importToId, importFromId, provider})!;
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
        = GetStaticProperty<string>(typeof(oci.DataOciDatabaseMigrationMigrations.DataOciDatabaseMigrationMigrations))!;

        [JsiiProperty(name: "advancedParameters", typeJson: "{\"fqn\":\"oci.dataOciDatabaseMigrationMigrations.DataOciDatabaseMigrationMigrationsAdvancedParametersList\"}")]
        public virtual oci.DataOciDatabaseMigrationMigrations.DataOciDatabaseMigrationMigrationsAdvancedParametersList AdvancedParameters
        {
            get => GetInstanceProperty<oci.DataOciDatabaseMigrationMigrations.DataOciDatabaseMigrationMigrationsAdvancedParametersList>()!;
        }

        [JsiiProperty(name: "advisorSettings", typeJson: "{\"fqn\":\"oci.dataOciDatabaseMigrationMigrations.DataOciDatabaseMigrationMigrationsAdvisorSettingsList\"}")]
        public virtual oci.DataOciDatabaseMigrationMigrations.DataOciDatabaseMigrationMigrationsAdvisorSettingsList AdvisorSettings
        {
            get => GetInstanceProperty<oci.DataOciDatabaseMigrationMigrations.DataOciDatabaseMigrationMigrationsAdvisorSettingsList>()!;
        }

        [JsiiProperty(name: "assessmentId", typeJson: "{\"primitive\":\"string\"}")]
        public virtual string AssessmentId
        {
            get => GetInstanceProperty<string>()!;
        }

        [JsiiProperty(name: "bulkIncludeExcludeData", typeJson: "{\"primitive\":\"string\"}")]
        public virtual string BulkIncludeExcludeData
        {
            get => GetInstanceProperty<string>()!;
        }

        [JsiiProperty(name: "compartmentId", typeJson: "{\"primitive\":\"string\"}")]
        public virtual string CompartmentId
        {
            get => GetInstanceProperty<string>()!;
        }

        [JsiiProperty(name: "databaseCombination", typeJson: "{\"primitive\":\"string\"}")]
        public virtual string DatabaseCombination
        {
            get => GetInstanceProperty<string>()!;
        }

        [JsiiProperty(name: "dataTransferMediumDetails", typeJson: "{\"fqn\":\"oci.dataOciDatabaseMigrationMigrations.DataOciDatabaseMigrationMigrationsDataTransferMediumDetailsList\"}")]
        public virtual oci.DataOciDatabaseMigrationMigrations.DataOciDatabaseMigrationMigrationsDataTransferMediumDetailsList DataTransferMediumDetails
        {
            get => GetInstanceProperty<oci.DataOciDatabaseMigrationMigrations.DataOciDatabaseMigrationMigrationsDataTransferMediumDetailsList>()!;
        }

        [JsiiProperty(name: "definedTags", typeJson: "{\"fqn\":\"cdktn.StringMap\"}")]
        public virtual Io.Cdktn.StringMap DefinedTags
        {
            get => GetInstanceProperty<Io.Cdktn.StringMap>()!;
        }

        [JsiiProperty(name: "description", typeJson: "{\"primitive\":\"string\"}")]
        public virtual string Description
        {
            get => GetInstanceProperty<string>()!;
        }

        [JsiiProperty(name: "displayName", typeJson: "{\"primitive\":\"string\"}")]
        public virtual string DisplayName
        {
            get => GetInstanceProperty<string>()!;
        }

        [JsiiProperty(name: "excludeObjects", typeJson: "{\"fqn\":\"oci.dataOciDatabaseMigrationMigrations.DataOciDatabaseMigrationMigrationsExcludeObjectsList\"}")]
        public virtual oci.DataOciDatabaseMigrationMigrations.DataOciDatabaseMigrationMigrationsExcludeObjectsList ExcludeObjects
        {
            get => GetInstanceProperty<oci.DataOciDatabaseMigrationMigrations.DataOciDatabaseMigrationMigrationsExcludeObjectsList>()!;
        }

        [JsiiProperty(name: "executingJobId", typeJson: "{\"primitive\":\"string\"}")]
        public virtual string ExecutingJobId
        {
            get => GetInstanceProperty<string>()!;
        }

        [JsiiProperty(name: "freeformTags", typeJson: "{\"fqn\":\"cdktn.StringMap\"}")]
        public virtual Io.Cdktn.StringMap FreeformTags
        {
            get => GetInstanceProperty<Io.Cdktn.StringMap>()!;
        }

        [JsiiProperty(name: "ggsDetails", typeJson: "{\"fqn\":\"oci.dataOciDatabaseMigrationMigrations.DataOciDatabaseMigrationMigrationsGgsDetailsList\"}")]
        public virtual oci.DataOciDatabaseMigrationMigrations.DataOciDatabaseMigrationMigrationsGgsDetailsList GgsDetails
        {
            get => GetInstanceProperty<oci.DataOciDatabaseMigrationMigrations.DataOciDatabaseMigrationMigrationsGgsDetailsList>()!;
        }

        [JsiiProperty(name: "hubDetails", typeJson: "{\"fqn\":\"oci.dataOciDatabaseMigrationMigrations.DataOciDatabaseMigrationMigrationsHubDetailsList\"}")]
        public virtual oci.DataOciDatabaseMigrationMigrations.DataOciDatabaseMigrationMigrationsHubDetailsList HubDetails
        {
            get => GetInstanceProperty<oci.DataOciDatabaseMigrationMigrations.DataOciDatabaseMigrationMigrationsHubDetailsList>()!;
        }

        [JsiiProperty(name: "id", typeJson: "{\"primitive\":\"string\"}")]
        public virtual string Id
        {
            get => GetInstanceProperty<string>()!;
        }

        [JsiiProperty(name: "includeObjects", typeJson: "{\"fqn\":\"oci.dataOciDatabaseMigrationMigrations.DataOciDatabaseMigrationMigrationsIncludeObjectsList\"}")]
        public virtual oci.DataOciDatabaseMigrationMigrations.DataOciDatabaseMigrationMigrationsIncludeObjectsList IncludeObjects
        {
            get => GetInstanceProperty<oci.DataOciDatabaseMigrationMigrations.DataOciDatabaseMigrationMigrationsIncludeObjectsList>()!;
        }

        [JsiiProperty(name: "initialLoadSettings", typeJson: "{\"fqn\":\"oci.dataOciDatabaseMigrationMigrations.DataOciDatabaseMigrationMigrationsInitialLoadSettingsList\"}")]
        public virtual oci.DataOciDatabaseMigrationMigrations.DataOciDatabaseMigrationMigrationsInitialLoadSettingsList InitialLoadSettings
        {
            get => GetInstanceProperty<oci.DataOciDatabaseMigrationMigrations.DataOciDatabaseMigrationMigrationsInitialLoadSettingsList>()!;
        }

        [JsiiProperty(name: "lifecycleDetails", typeJson: "{\"primitive\":\"string\"}")]
        public virtual string LifecycleDetails
        {
            get => GetInstanceProperty<string>()!;
        }

        [JsiiProperty(name: "runDataVerificationTrigger", typeJson: "{\"primitive\":\"number\"}")]
        public virtual double RunDataVerificationTrigger
        {
            get => GetInstanceProperty<double>()!;
        }

        [JsiiProperty(name: "sourceContainerDatabaseConnectionId", typeJson: "{\"primitive\":\"string\"}")]
        public virtual string SourceContainerDatabaseConnectionId
        {
            get => GetInstanceProperty<string>()!;
        }

        [JsiiProperty(name: "sourceDatabaseConnectionId", typeJson: "{\"primitive\":\"string\"}")]
        public virtual string SourceDatabaseConnectionId
        {
            get => GetInstanceProperty<string>()!;
        }

        [JsiiProperty(name: "sourceStandbyDatabaseConnectionId", typeJson: "{\"primitive\":\"string\"}")]
        public virtual string SourceStandbyDatabaseConnectionId
        {
            get => GetInstanceProperty<string>()!;
        }

        [JsiiProperty(name: "state", typeJson: "{\"primitive\":\"string\"}")]
        public virtual string State
        {
            get => GetInstanceProperty<string>()!;
        }

        [JsiiProperty(name: "systemTags", typeJson: "{\"fqn\":\"cdktn.StringMap\"}")]
        public virtual Io.Cdktn.StringMap SystemTags
        {
            get => GetInstanceProperty<Io.Cdktn.StringMap>()!;
        }

        [JsiiProperty(name: "targetDatabaseConnectionId", typeJson: "{\"primitive\":\"string\"}")]
        public virtual string TargetDatabaseConnectionId
        {
            get => GetInstanceProperty<string>()!;
        }

        [JsiiProperty(name: "timeCreated", typeJson: "{\"primitive\":\"string\"}")]
        public virtual string TimeCreated
        {
            get => GetInstanceProperty<string>()!;
        }

        [JsiiProperty(name: "timeLastMigration", typeJson: "{\"primitive\":\"string\"}")]
        public virtual string TimeLastMigration
        {
            get => GetInstanceProperty<string>()!;
        }

        [JsiiProperty(name: "timeUpdated", typeJson: "{\"primitive\":\"string\"}")]
        public virtual string TimeUpdated
        {
            get => GetInstanceProperty<string>()!;
        }

        [JsiiProperty(name: "type", typeJson: "{\"primitive\":\"string\"}")]
        public virtual string Type
        {
            get => GetInstanceProperty<string>()!;
        }

        [JsiiProperty(name: "waitAfter", typeJson: "{\"primitive\":\"string\"}")]
        public virtual string WaitAfter
        {
            get => GetInstanceProperty<string>()!;
        }

        [JsiiOptional]
        [JsiiProperty(name: "migrationIdInput", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
        public virtual string? MigrationIdInput
        {
            get => GetInstanceProperty<string?>();
        }

        [JsiiProperty(name: "migrationId", typeJson: "{\"primitive\":\"string\"}")]
        public virtual string MigrationId
        {
            get => GetInstanceProperty<string>()!;
            set => SetInstanceProperty(value);
        }
    }
}
