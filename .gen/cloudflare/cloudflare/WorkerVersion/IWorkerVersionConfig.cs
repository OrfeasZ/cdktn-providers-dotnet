using Amazon.JSII.Runtime.Deputy;

#pragma warning disable CS0672,CS0809,CS1591

namespace cloudflare.WorkerVersion
{
    [JsiiInterface(nativeType: typeof(IWorkerVersionConfig), fullyQualifiedName: "cloudflare.workerVersion.WorkerVersionConfig")]
    public interface IWorkerVersionConfig : Io.Cdktn.ITerraformMetaArguments
    {
        /// <summary>Identifier.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/cloudflare/cloudflare/5.30.0/docs/resources/worker_version#account_id WorkerVersion#account_id}
        /// </remarks>
        [JsiiProperty(name: "accountId", typeJson: "{\"primitive\":\"string\"}")]
        string AccountId
        {
            get;
        }

        /// <summary>Identifier for the Worker, which can be ID or name.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/cloudflare/cloudflare/5.30.0/docs/resources/worker_version#worker_id WorkerVersion#worker_id}
        /// </remarks>
        [JsiiProperty(name: "workerId", typeJson: "{\"primitive\":\"string\"}")]
        string WorkerId
        {
            get;
        }

        /// <summary>Metadata about the version.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/cloudflare/cloudflare/5.30.0/docs/resources/worker_version#annotations WorkerVersion#annotations}
        /// </remarks>
        [JsiiProperty(name: "annotations", typeJson: "{\"fqn\":\"cloudflare.workerVersion.WorkerVersionAnnotations\"}", isOptional: true)]
        [Amazon.JSII.Runtime.Deputy.JsiiOptional]
        cloudflare.WorkerVersion.IWorkerVersionAnnotations? Annotations
        {
            get
            {
                return null;
            }
        }

        /// <summary>Configuration for assets within a Worker.</summary>
        /// <remarks>
        /// <a href="https://developers.cloudflare.com/workers/static-assets/headers/#custom-headers"><c>_headers</c></a> and
        /// <a href="https://developers.cloudflare.com/workers/static-assets/redirects/"><c>_redirects</c></a> files should be
        /// included as modules named <c>_headers</c> and <c>_redirects</c> with content type <c>text/plain</c>.
        ///
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/cloudflare/cloudflare/5.30.0/docs/resources/worker_version#assets WorkerVersion#assets}
        /// </remarks>
        [JsiiProperty(name: "assets", typeJson: "{\"fqn\":\"cloudflare.workerVersion.WorkerVersionAssets\"}", isOptional: true)]
        [Amazon.JSII.Runtime.Deputy.JsiiOptional]
        cloudflare.WorkerVersion.IWorkerVersionAssets? Assets
        {
            get
            {
                return null;
            }
        }

        /// <summary>Bindings attached to the version, as an array of objects that each name themselves.</summary>
        /// <remarks>
        /// A create or patch request can send
        /// <c>bindings</c> or <c>env</c>, and a read returns both. A request that
        /// sends both fails with error 10021.
        ///
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/cloudflare/cloudflare/5.30.0/docs/resources/worker_version#bindings WorkerVersion#bindings}
        /// <para>Type union: either <see cref="Io.Cdktn.IResolvable" /> or (<see cref="cloudflare.WorkerVersion.IWorkerVersionBindings" />)[]</para>
        /// </remarks>
        [JsiiProperty(name: "bindings", typeJson: "{\"union\":{\"types\":[{\"fqn\":\"cdktn.IResolvable\"},{\"collection\":{\"elementtype\":{\"fqn\":\"cloudflare.workerVersion.WorkerVersionBindings\"},\"kind\":\"array\"}}]}}", isOptional: true)]
        [Amazon.JSII.Runtime.Deputy.JsiiOptional]
        object? Bindings
        {
            get
            {
                return null;
            }
        }

        /// <summary>Global CacheW configuration for the Worker.</summary>
        /// <remarks>
        /// When caching is on,
        /// the platform provisions a <c>cloudflare.app</c> zone for the Worker.
        /// A <c>type: worker</c> entry in the <c>exports</c> map can override this
        /// value for a single entrypoint.
        ///
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/cloudflare/cloudflare/5.30.0/docs/resources/worker_version#cache_options WorkerVersion#cache_options}
        /// </remarks>
        [JsiiProperty(name: "cacheOptions", typeJson: "{\"fqn\":\"cloudflare.workerVersion.WorkerVersionCacheOptions\"}", isOptional: true)]
        [Amazon.JSII.Runtime.Deputy.JsiiOptional]
        cloudflare.WorkerVersion.IWorkerVersionCacheOptions? CacheOptions
        {
            get
            {
                return null;
            }
        }

        /// <summary>Date indicating targeted support in the Workers runtime.</summary>
        /// <remarks>
        /// Backwards incompatible fixes to the runtime following this date will not affect this Worker.
        ///
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/cloudflare/cloudflare/5.30.0/docs/resources/worker_version#compatibility_date WorkerVersion#compatibility_date}
        /// </remarks>
        [JsiiProperty(name: "compatibilityDate", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
        [Amazon.JSII.Runtime.Deputy.JsiiOptional]
        string? CompatibilityDate
        {
            get
            {
                return null;
            }
        }

        /// <summary>Enables or disables specific Workers runtime features, such as upcoming features or changes outside the `compatibility_date`.</summary>
        /// <remarks>
        /// Responses list only the flags this version sets explicitly and exclude behavior that <c>compatibility_date</c> enables. Responses omit the field when the list is empty, so a missing field means the version sets zero flags.
        ///
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/cloudflare/cloudflare/5.30.0/docs/resources/worker_version#compatibility_flags WorkerVersion#compatibility_flags}
        /// </remarks>
        [JsiiProperty(name: "compatibilityFlags", typeJson: "{\"collection\":{\"elementtype\":{\"primitive\":\"string\"},\"kind\":\"array\"}}", isOptional: true)]
        [Amazon.JSII.Runtime.Deputy.JsiiOptional]
        string[]? CompatibilityFlags
        {
            get
            {
                return null;
            }
        }

        /// <summary>List of containers attached to a Worker.</summary>
        /// <remarks>
        /// Containers can only be attached to Durable Object classes of this Worker script.
        ///
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/cloudflare/cloudflare/5.30.0/docs/resources/worker_version#containers WorkerVersion#containers}
        /// <para>Type union: either <see cref="Io.Cdktn.IResolvable" /> or (<see cref="cloudflare.WorkerVersion.IWorkerVersionContainers" />)[]</para>
        /// </remarks>
        [JsiiProperty(name: "containers", typeJson: "{\"union\":{\"types\":[{\"fqn\":\"cdktn.IResolvable\"},{\"collection\":{\"elementtype\":{\"fqn\":\"cloudflare.workerVersion.WorkerVersionContainers\"},\"kind\":\"array\"}}]}}", isOptional: true)]
        [Amazon.JSII.Runtime.Deputy.JsiiOptional]
        object? Containers
        {
            get
            {
                return null;
            }
        }

        /// <summary>If true, a deployment will be created that sends 100% of traffic to the new version.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/cloudflare/cloudflare/5.30.0/docs/resources/worker_version#deploy WorkerVersion#deploy}
        /// <para>Type union: either bool or <see cref="Io.Cdktn.IResolvable" /></para>
        /// </remarks>
        [JsiiProperty(name: "deploy", typeJson: "{\"union\":{\"types\":[{\"primitive\":\"boolean\"},{\"fqn\":\"cdktn.IResolvable\"}]}}", isOptional: true)]
        [Amazon.JSII.Runtime.Deputy.JsiiOptional]
        object? Deploy
        {
            get
            {
                return null;
            }
        }

        /// <summary>Declarative exports for the version, including Durable Object classes (with their `storage` backend) and named Worker entrypoints.</summary>
        /// <remarks>
        /// On reads, tombstoned lifecycle entries are
        /// omitted, so only live exports (<c>created</c> and
        /// <c>expecting-transfer</c>) are returned. <c>exports</c> and <c>migrations</c>
        /// are mutually exclusive on upload.
        ///
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/cloudflare/cloudflare/5.30.0/docs/resources/worker_version#exports WorkerVersion#exports}
        /// <para>Type union: either <see cref="Io.Cdktn.IResolvable" /> or Dictionary&lt;string, <see cref="cloudflare.WorkerVersion.IWorkerVersionExports" />&gt;</para>
        /// </remarks>
        [JsiiProperty(name: "exports", typeJson: "{\"union\":{\"types\":[{\"fqn\":\"cdktn.IResolvable\"},{\"collection\":{\"elementtype\":{\"fqn\":\"cloudflare.workerVersion.WorkerVersionExports\"},\"kind\":\"map\"}}]}}", isOptional: true)]
        [Amazon.JSII.Runtime.Deputy.JsiiOptional]
        object? Exports
        {
            get
            {
                return null;
            }
        }

        /// <summary>Optional properties to include in the response.</summary>
        /// <remarks>
        /// <c>modules</c> includes the <c>modules</c> property, which contains code and may add several megabytes to the response size. <c>modules,sourcemaps</c> also includes the version's source maps in <c>modules</c>.
        /// Available values: "modules", "modules,sourcemaps".
        ///
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/cloudflare/cloudflare/5.30.0/docs/resources/worker_version#include WorkerVersion#include}
        /// </remarks>
        [JsiiProperty(name: "include", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
        [Amazon.JSII.Runtime.Deputy.JsiiOptional]
        string? Include
        {
            get
            {
                return null;
            }
        }

        /// <summary>Resource limits enforced at runtime.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/cloudflare/cloudflare/5.30.0/docs/resources/worker_version#limits WorkerVersion#limits}
        /// </remarks>
        [JsiiProperty(name: "limits", typeJson: "{\"fqn\":\"cloudflare.workerVersion.WorkerVersionLimits\"}", isOptional: true)]
        [Amazon.JSII.Runtime.Deputy.JsiiOptional]
        cloudflare.WorkerVersion.IWorkerVersionLimits? Limits
        {
            get
            {
                return null;
            }
        }

        /// <summary>The name of the main module in the `modules` array (e.g. the name of the module that exports a `fetch` handler).</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/cloudflare/cloudflare/5.30.0/docs/resources/worker_version#main_module WorkerVersion#main_module}
        /// </remarks>
        [JsiiProperty(name: "mainModule", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
        [Amazon.JSII.Runtime.Deputy.JsiiOptional]
        string? MainModule
        {
            get
            {
                return null;
            }
        }

        /// <summary>Migrations for Durable Objects associated with the version. Migrations are applied when the version is deployed.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/cloudflare/cloudflare/5.30.0/docs/resources/worker_version#migrations WorkerVersion#migrations}
        /// </remarks>
        [JsiiProperty(name: "migrations", typeJson: "{\"fqn\":\"cloudflare.workerVersion.WorkerVersionMigrations\"}", isOptional: true)]
        [Amazon.JSII.Runtime.Deputy.JsiiOptional]
        cloudflare.WorkerVersion.IWorkerVersionMigrations? Migrations
        {
            get
            {
                return null;
            }
        }

        /// <summary>Code, sourcemaps, and other content used at runtime.</summary>
        /// <remarks>
        /// Source maps use content type <c>application/source-map</c>. Responses include them only when requested with
        /// <c>include=modules,sourcemaps</c>. Workers stores the source map fields used to remap stack traces, so a returned
        /// source map is equivalent to the uploaded file but not byte-identical.
        ///
        /// This includes <a href="https://developers.cloudflare.com/workers/static-assets/headers/#custom-headers"><c>_headers</c></a> and
        /// <a href="https://developers.cloudflare.com/workers/static-assets/redirects/"><c>_redirects</c></a> files used to configure
        /// <a href="https://developers.cloudflare.com/workers/static-assets/">Static Assets</a>. <c>_headers</c> and <c>_redirects</c> files should be
        /// included as modules named <c>_headers</c> and <c>_redirects</c> with content type <c>text/plain</c>.
        ///
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/cloudflare/cloudflare/5.30.0/docs/resources/worker_version#modules WorkerVersion#modules}
        /// <para>Type union: either <see cref="Io.Cdktn.IResolvable" /> or (<see cref="cloudflare.WorkerVersion.IWorkerVersionModules" />)[]</para>
        /// </remarks>
        [JsiiProperty(name: "modules", typeJson: "{\"union\":{\"types\":[{\"fqn\":\"cdktn.IResolvable\"},{\"collection\":{\"elementtype\":{\"fqn\":\"cloudflare.workerVersion.WorkerVersionModules\"},\"kind\":\"array\"}}]}}", isOptional: true)]
        [Amazon.JSII.Runtime.Deputy.JsiiOptional]
        object? Modules
        {
            get
            {
                return null;
            }
        }

        /// <summary>The list of npm packages that were installed and used when this Worker version was built.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/cloudflare/cloudflare/5.30.0/docs/resources/worker_version#package_dependencies WorkerVersion#package_dependencies}
        /// <para>Type union: either <see cref="Io.Cdktn.IResolvable" /> or (<see cref="cloudflare.WorkerVersion.IWorkerVersionPackageDependencies" />)[]</para>
        /// </remarks>
        [JsiiProperty(name: "packageDependencies", typeJson: "{\"union\":{\"types\":[{\"fqn\":\"cdktn.IResolvable\"},{\"collection\":{\"elementtype\":{\"fqn\":\"cloudflare.workerVersion.WorkerVersionPackageDependencies\"},\"kind\":\"array\"}}]}}", isOptional: true)]
        [Amazon.JSII.Runtime.Deputy.JsiiOptional]
        object? PackageDependencies
        {
            get
            {
                return null;
            }
        }

        /// <summary>Configuration for [Smart Placement](https://developers.cloudflare.com/workers/configuration/smart-placement). Specify mode='smart' for Smart Placement, or one of region/hostname/host.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/cloudflare/cloudflare/5.30.0/docs/resources/worker_version#placement WorkerVersion#placement}
        /// </remarks>
        [JsiiProperty(name: "placement", typeJson: "{\"fqn\":\"cloudflare.workerVersion.WorkerVersionPlacement\"}", isOptional: true)]
        [Amazon.JSII.Runtime.Deputy.JsiiOptional]
        cloudflare.WorkerVersion.IWorkerVersionPlacement? Placement
        {
            get
            {
                return null;
            }
        }

        /// <summary>Usage model for the version. Available values: "standard", "bundled", "unbound".</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/cloudflare/cloudflare/5.30.0/docs/resources/worker_version#usage_model WorkerVersion#usage_model}
        /// </remarks>
        [JsiiProperty(name: "usageModel", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
        [Amazon.JSII.Runtime.Deputy.JsiiOptional]
        string? UsageModel
        {
            get
            {
                return null;
            }
        }

        [JsiiTypeProxy(nativeType: typeof(IWorkerVersionConfig), fullyQualifiedName: "cloudflare.workerVersion.WorkerVersionConfig")]
        internal sealed class _Proxy : DeputyBase, cloudflare.WorkerVersion.IWorkerVersionConfig
        {
            private _Proxy(ByRefValue reference): base(reference)
            {
            }

            /// <summary>Identifier.</summary>
            /// <remarks>
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/cloudflare/cloudflare/5.30.0/docs/resources/worker_version#account_id WorkerVersion#account_id}
            /// </remarks>
            [JsiiProperty(name: "accountId", typeJson: "{\"primitive\":\"string\"}")]
            public string AccountId
            {
                get => GetInstanceProperty<string>()!;
            }

            /// <summary>Identifier for the Worker, which can be ID or name.</summary>
            /// <remarks>
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/cloudflare/cloudflare/5.30.0/docs/resources/worker_version#worker_id WorkerVersion#worker_id}
            /// </remarks>
            [JsiiProperty(name: "workerId", typeJson: "{\"primitive\":\"string\"}")]
            public string WorkerId
            {
                get => GetInstanceProperty<string>()!;
            }

            /// <summary>Metadata about the version.</summary>
            /// <remarks>
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/cloudflare/cloudflare/5.30.0/docs/resources/worker_version#annotations WorkerVersion#annotations}
            /// </remarks>
            [JsiiOptional]
            [JsiiProperty(name: "annotations", typeJson: "{\"fqn\":\"cloudflare.workerVersion.WorkerVersionAnnotations\"}", isOptional: true)]
            public cloudflare.WorkerVersion.IWorkerVersionAnnotations? Annotations
            {
                get => GetInstanceProperty<cloudflare.WorkerVersion.IWorkerVersionAnnotations?>();
            }

            /// <summary>Configuration for assets within a Worker.</summary>
            /// <remarks>
            /// <a href="https://developers.cloudflare.com/workers/static-assets/headers/#custom-headers"><c>_headers</c></a> and
            /// <a href="https://developers.cloudflare.com/workers/static-assets/redirects/"><c>_redirects</c></a> files should be
            /// included as modules named <c>_headers</c> and <c>_redirects</c> with content type <c>text/plain</c>.
            ///
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/cloudflare/cloudflare/5.30.0/docs/resources/worker_version#assets WorkerVersion#assets}
            /// </remarks>
            [JsiiOptional]
            [JsiiProperty(name: "assets", typeJson: "{\"fqn\":\"cloudflare.workerVersion.WorkerVersionAssets\"}", isOptional: true)]
            public cloudflare.WorkerVersion.IWorkerVersionAssets? Assets
            {
                get => GetInstanceProperty<cloudflare.WorkerVersion.IWorkerVersionAssets?>();
            }

            /// <summary>Bindings attached to the version, as an array of objects that each name themselves.</summary>
            /// <remarks>
            /// A create or patch request can send
            /// <c>bindings</c> or <c>env</c>, and a read returns both. A request that
            /// sends both fails with error 10021.
            ///
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/cloudflare/cloudflare/5.30.0/docs/resources/worker_version#bindings WorkerVersion#bindings}
            /// <para>Type union: either <see cref="Io.Cdktn.IResolvable" /> or (<see cref="cloudflare.WorkerVersion.IWorkerVersionBindings" />)[]</para>
            /// </remarks>
            [JsiiOptional]
            [JsiiProperty(name: "bindings", typeJson: "{\"union\":{\"types\":[{\"fqn\":\"cdktn.IResolvable\"},{\"collection\":{\"elementtype\":{\"fqn\":\"cloudflare.workerVersion.WorkerVersionBindings\"},\"kind\":\"array\"}}]}}", isOptional: true)]
            public object? Bindings
            {
                get => GetInstanceProperty<object?>();
            }

            /// <summary>Global CacheW configuration for the Worker.</summary>
            /// <remarks>
            /// When caching is on,
            /// the platform provisions a <c>cloudflare.app</c> zone for the Worker.
            /// A <c>type: worker</c> entry in the <c>exports</c> map can override this
            /// value for a single entrypoint.
            ///
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/cloudflare/cloudflare/5.30.0/docs/resources/worker_version#cache_options WorkerVersion#cache_options}
            /// </remarks>
            [JsiiOptional]
            [JsiiProperty(name: "cacheOptions", typeJson: "{\"fqn\":\"cloudflare.workerVersion.WorkerVersionCacheOptions\"}", isOptional: true)]
            public cloudflare.WorkerVersion.IWorkerVersionCacheOptions? CacheOptions
            {
                get => GetInstanceProperty<cloudflare.WorkerVersion.IWorkerVersionCacheOptions?>();
            }

            /// <summary>Date indicating targeted support in the Workers runtime.</summary>
            /// <remarks>
            /// Backwards incompatible fixes to the runtime following this date will not affect this Worker.
            ///
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/cloudflare/cloudflare/5.30.0/docs/resources/worker_version#compatibility_date WorkerVersion#compatibility_date}
            /// </remarks>
            [JsiiOptional]
            [JsiiProperty(name: "compatibilityDate", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
            public string? CompatibilityDate
            {
                get => GetInstanceProperty<string?>();
            }

            /// <summary>Enables or disables specific Workers runtime features, such as upcoming features or changes outside the `compatibility_date`.</summary>
            /// <remarks>
            /// Responses list only the flags this version sets explicitly and exclude behavior that <c>compatibility_date</c> enables. Responses omit the field when the list is empty, so a missing field means the version sets zero flags.
            ///
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/cloudflare/cloudflare/5.30.0/docs/resources/worker_version#compatibility_flags WorkerVersion#compatibility_flags}
            /// </remarks>
            [JsiiOptional]
            [JsiiProperty(name: "compatibilityFlags", typeJson: "{\"collection\":{\"elementtype\":{\"primitive\":\"string\"},\"kind\":\"array\"}}", isOptional: true)]
            public string[]? CompatibilityFlags
            {
                get => GetInstanceProperty<string[]?>();
            }

            /// <summary>List of containers attached to a Worker.</summary>
            /// <remarks>
            /// Containers can only be attached to Durable Object classes of this Worker script.
            ///
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/cloudflare/cloudflare/5.30.0/docs/resources/worker_version#containers WorkerVersion#containers}
            /// <para>Type union: either <see cref="Io.Cdktn.IResolvable" /> or (<see cref="cloudflare.WorkerVersion.IWorkerVersionContainers" />)[]</para>
            /// </remarks>
            [JsiiOptional]
            [JsiiProperty(name: "containers", typeJson: "{\"union\":{\"types\":[{\"fqn\":\"cdktn.IResolvable\"},{\"collection\":{\"elementtype\":{\"fqn\":\"cloudflare.workerVersion.WorkerVersionContainers\"},\"kind\":\"array\"}}]}}", isOptional: true)]
            public object? Containers
            {
                get => GetInstanceProperty<object?>();
            }

            /// <summary>If true, a deployment will be created that sends 100% of traffic to the new version.</summary>
            /// <remarks>
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/cloudflare/cloudflare/5.30.0/docs/resources/worker_version#deploy WorkerVersion#deploy}
            /// <para>Type union: either bool or <see cref="Io.Cdktn.IResolvable" /></para>
            /// </remarks>
            [JsiiOptional]
            [JsiiProperty(name: "deploy", typeJson: "{\"union\":{\"types\":[{\"primitive\":\"boolean\"},{\"fqn\":\"cdktn.IResolvable\"}]}}", isOptional: true)]
            public object? Deploy
            {
                get => GetInstanceProperty<object?>();
            }

            /// <summary>Declarative exports for the version, including Durable Object classes (with their `storage` backend) and named Worker entrypoints.</summary>
            /// <remarks>
            /// On reads, tombstoned lifecycle entries are
            /// omitted, so only live exports (<c>created</c> and
            /// <c>expecting-transfer</c>) are returned. <c>exports</c> and <c>migrations</c>
            /// are mutually exclusive on upload.
            ///
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/cloudflare/cloudflare/5.30.0/docs/resources/worker_version#exports WorkerVersion#exports}
            /// <para>Type union: either <see cref="Io.Cdktn.IResolvable" /> or Dictionary&lt;string, <see cref="cloudflare.WorkerVersion.IWorkerVersionExports" />&gt;</para>
            /// </remarks>
            [JsiiOptional]
            [JsiiProperty(name: "exports", typeJson: "{\"union\":{\"types\":[{\"fqn\":\"cdktn.IResolvable\"},{\"collection\":{\"elementtype\":{\"fqn\":\"cloudflare.workerVersion.WorkerVersionExports\"},\"kind\":\"map\"}}]}}", isOptional: true)]
            public object? Exports
            {
                get => GetInstanceProperty<object?>();
            }

            /// <summary>Optional properties to include in the response.</summary>
            /// <remarks>
            /// <c>modules</c> includes the <c>modules</c> property, which contains code and may add several megabytes to the response size. <c>modules,sourcemaps</c> also includes the version's source maps in <c>modules</c>.
            /// Available values: "modules", "modules,sourcemaps".
            ///
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/cloudflare/cloudflare/5.30.0/docs/resources/worker_version#include WorkerVersion#include}
            /// </remarks>
            [JsiiOptional]
            [JsiiProperty(name: "include", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
            public string? Include
            {
                get => GetInstanceProperty<string?>();
            }

            /// <summary>Resource limits enforced at runtime.</summary>
            /// <remarks>
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/cloudflare/cloudflare/5.30.0/docs/resources/worker_version#limits WorkerVersion#limits}
            /// </remarks>
            [JsiiOptional]
            [JsiiProperty(name: "limits", typeJson: "{\"fqn\":\"cloudflare.workerVersion.WorkerVersionLimits\"}", isOptional: true)]
            public cloudflare.WorkerVersion.IWorkerVersionLimits? Limits
            {
                get => GetInstanceProperty<cloudflare.WorkerVersion.IWorkerVersionLimits?>();
            }

            /// <summary>The name of the main module in the `modules` array (e.g. the name of the module that exports a `fetch` handler).</summary>
            /// <remarks>
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/cloudflare/cloudflare/5.30.0/docs/resources/worker_version#main_module WorkerVersion#main_module}
            /// </remarks>
            [JsiiOptional]
            [JsiiProperty(name: "mainModule", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
            public string? MainModule
            {
                get => GetInstanceProperty<string?>();
            }

            /// <summary>Migrations for Durable Objects associated with the version. Migrations are applied when the version is deployed.</summary>
            /// <remarks>
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/cloudflare/cloudflare/5.30.0/docs/resources/worker_version#migrations WorkerVersion#migrations}
            /// </remarks>
            [JsiiOptional]
            [JsiiProperty(name: "migrations", typeJson: "{\"fqn\":\"cloudflare.workerVersion.WorkerVersionMigrations\"}", isOptional: true)]
            public cloudflare.WorkerVersion.IWorkerVersionMigrations? Migrations
            {
                get => GetInstanceProperty<cloudflare.WorkerVersion.IWorkerVersionMigrations?>();
            }

            /// <summary>Code, sourcemaps, and other content used at runtime.</summary>
            /// <remarks>
            /// Source maps use content type <c>application/source-map</c>. Responses include them only when requested with
            /// <c>include=modules,sourcemaps</c>. Workers stores the source map fields used to remap stack traces, so a returned
            /// source map is equivalent to the uploaded file but not byte-identical.
            ///
            /// This includes <a href="https://developers.cloudflare.com/workers/static-assets/headers/#custom-headers"><c>_headers</c></a> and
            /// <a href="https://developers.cloudflare.com/workers/static-assets/redirects/"><c>_redirects</c></a> files used to configure
            /// <a href="https://developers.cloudflare.com/workers/static-assets/">Static Assets</a>. <c>_headers</c> and <c>_redirects</c> files should be
            /// included as modules named <c>_headers</c> and <c>_redirects</c> with content type <c>text/plain</c>.
            ///
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/cloudflare/cloudflare/5.30.0/docs/resources/worker_version#modules WorkerVersion#modules}
            /// <para>Type union: either <see cref="Io.Cdktn.IResolvable" /> or (<see cref="cloudflare.WorkerVersion.IWorkerVersionModules" />)[]</para>
            /// </remarks>
            [JsiiOptional]
            [JsiiProperty(name: "modules", typeJson: "{\"union\":{\"types\":[{\"fqn\":\"cdktn.IResolvable\"},{\"collection\":{\"elementtype\":{\"fqn\":\"cloudflare.workerVersion.WorkerVersionModules\"},\"kind\":\"array\"}}]}}", isOptional: true)]
            public object? Modules
            {
                get => GetInstanceProperty<object?>();
            }

            /// <summary>The list of npm packages that were installed and used when this Worker version was built.</summary>
            /// <remarks>
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/cloudflare/cloudflare/5.30.0/docs/resources/worker_version#package_dependencies WorkerVersion#package_dependencies}
            /// <para>Type union: either <see cref="Io.Cdktn.IResolvable" /> or (<see cref="cloudflare.WorkerVersion.IWorkerVersionPackageDependencies" />)[]</para>
            /// </remarks>
            [JsiiOptional]
            [JsiiProperty(name: "packageDependencies", typeJson: "{\"union\":{\"types\":[{\"fqn\":\"cdktn.IResolvable\"},{\"collection\":{\"elementtype\":{\"fqn\":\"cloudflare.workerVersion.WorkerVersionPackageDependencies\"},\"kind\":\"array\"}}]}}", isOptional: true)]
            public object? PackageDependencies
            {
                get => GetInstanceProperty<object?>();
            }

            /// <summary>Configuration for [Smart Placement](https://developers.cloudflare.com/workers/configuration/smart-placement). Specify mode='smart' for Smart Placement, or one of region/hostname/host.</summary>
            /// <remarks>
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/cloudflare/cloudflare/5.30.0/docs/resources/worker_version#placement WorkerVersion#placement}
            /// </remarks>
            [JsiiOptional]
            [JsiiProperty(name: "placement", typeJson: "{\"fqn\":\"cloudflare.workerVersion.WorkerVersionPlacement\"}", isOptional: true)]
            public cloudflare.WorkerVersion.IWorkerVersionPlacement? Placement
            {
                get => GetInstanceProperty<cloudflare.WorkerVersion.IWorkerVersionPlacement?>();
            }

            /// <summary>Usage model for the version. Available values: "standard", "bundled", "unbound".</summary>
            /// <remarks>
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/cloudflare/cloudflare/5.30.0/docs/resources/worker_version#usage_model WorkerVersion#usage_model}
            /// </remarks>
            [JsiiOptional]
            [JsiiProperty(name: "usageModel", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
            public string? UsageModel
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
