using Amazon.JSII.Runtime.Deputy;

#pragma warning disable CS0672,CS0809,CS1591

namespace oci.OpensearchOpensearchClusterPipeline
{
    [JsiiClass(nativeType: typeof(oci.OpensearchOpensearchClusterPipeline.OpensearchOpensearchClusterPipelineLoggingConfigOutputReference), fullyQualifiedName: "oci.opensearchOpensearchClusterPipeline.OpensearchOpensearchClusterPipelineLoggingConfigOutputReference", parametersJson: "[{\"docs\":{\"summary\":\"The parent resource.\"},\"name\":\"terraformResource\",\"type\":{\"fqn\":\"cdktn.IInterpolatingParent\"}},{\"docs\":{\"summary\":\"The attribute on the parent resource this class is referencing.\"},\"name\":\"terraformAttribute\",\"type\":{\"primitive\":\"string\"}}]")]
    public class OpensearchOpensearchClusterPipelineLoggingConfigOutputReference : Io.Cdktn.ComplexObject
    {
        /// <param name="terraformResource">The parent resource.</param>
        /// <param name="terraformAttribute">The attribute on the parent resource this class is referencing.</param>
        public OpensearchOpensearchClusterPipelineLoggingConfigOutputReference(Io.Cdktn.IInterpolatingParent terraformResource, string terraformAttribute): base(_MakeDeputyProps(terraformResource, terraformAttribute))
        {
        }

        [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
        private static DeputyProps _MakeDeputyProps(Io.Cdktn.IInterpolatingParent terraformResource, string terraformAttribute)
        {
            return new DeputyProps(new object?[]{terraformResource, terraformAttribute});
        }

        /// <summary>Used by jsii to construct an instance of this class from a Javascript-owned object reference</summary>
        /// <param name="reference">The Javascript-owned object reference</param>
        [System.ComponentModel.EditorBrowsable(System.ComponentModel.EditorBrowsableState.Never)]
        protected OpensearchOpensearchClusterPipelineLoggingConfigOutputReference(ByRefValue reference): base(reference)
        {
        }

        /// <summary>Used by jsii to construct an instance of this class from DeputyProps</summary>
        /// <param name="props">The deputy props</param>
        [System.ComponentModel.EditorBrowsable(System.ComponentModel.EditorBrowsableState.Never)]
        protected OpensearchOpensearchClusterPipelineLoggingConfigOutputReference(DeputyProps props): base(props)
        {
        }

        /// <param name="value">Type union: either <see cref="Io.Cdktn.IResolvable" /> or (<see cref="oci.OpensearchOpensearchClusterPipeline.IOpensearchOpensearchClusterPipelineLoggingConfigOpenSearchLoggingConfig" />)[]</param>
        [JsiiMethod(name: "putOpenSearchLoggingConfig", parametersJson: "[{\"name\":\"value\",\"type\":{\"union\":{\"types\":[{\"fqn\":\"cdktn.IResolvable\"},{\"collection\":{\"elementtype\":{\"fqn\":\"oci.opensearchOpensearchClusterPipeline.OpensearchOpensearchClusterPipelineLoggingConfigOpenSearchLoggingConfig\"},\"kind\":\"array\"}}]}}}]")]
        public virtual void PutOpenSearchLoggingConfig(object @value)
        {
            if (Amazon.JSII.Runtime.Configuration.RuntimeTypeChecking)
            {
                switch (@value)
                {
                    case Io.Cdktn.IResolvable cast_2ed7d7:
                        break;
                    case oci.OpensearchOpensearchClusterPipeline.IOpensearchOpensearchClusterPipelineLoggingConfigOpenSearchLoggingConfig[] cast_2ed7d7:
                        break;
                    case Amazon.JSII.Runtime.Deputy.AnonymousObject cast_2ed7d7:
                        // Not enough information to type-check...
                        break;
                    case null:
                        throw new System.ArgumentException($"Expected argument {nameof(@value)} to be one of: {typeof(Io.Cdktn.IResolvable).FullName}, {typeof(oci.OpensearchOpensearchClusterPipeline.IOpensearchOpensearchClusterPipelineLoggingConfigOpenSearchLoggingConfig).FullName}[]; received null", nameof(@value));
                    default:
                        throw new System.ArgumentException($"Expected argument {nameof(@value)} to be one of: {typeof(Io.Cdktn.IResolvable).FullName}, {typeof(oci.OpensearchOpensearchClusterPipeline.IOpensearchOpensearchClusterPipelineLoggingConfigOpenSearchLoggingConfig).FullName}[]; received {@value.GetType().FullName}", nameof(@value));
                }
            }
            InvokeInstanceVoidMethod(new System.Type[]{typeof(object)}, new object[]{@value});
        }

        [JsiiMethod(name: "resetOpenSearchLoggingConfig")]
        public virtual void ResetOpenSearchLoggingConfig()
        {
            InvokeInstanceVoidMethod(new System.Type[]{}, new object[]{});
        }

        [JsiiProperty(name: "openSearchLoggingConfig", typeJson: "{\"fqn\":\"oci.opensearchOpensearchClusterPipeline.OpensearchOpensearchClusterPipelineLoggingConfigOpenSearchLoggingConfigList\"}")]
        public virtual oci.OpensearchOpensearchClusterPipeline.OpensearchOpensearchClusterPipelineLoggingConfigOpenSearchLoggingConfigList OpenSearchLoggingConfig
        {
            get => GetInstanceProperty<oci.OpensearchOpensearchClusterPipeline.OpensearchOpensearchClusterPipelineLoggingConfigOpenSearchLoggingConfigList>()!;
        }

        /// <remarks>
        /// <para>Type union: either <see cref="Io.Cdktn.IResolvable" /> or (<see cref="oci.OpensearchOpensearchClusterPipeline.IOpensearchOpensearchClusterPipelineLoggingConfigOpenSearchLoggingConfig" />)[]</para>
        /// </remarks>
        [JsiiOptional]
        [JsiiProperty(name: "openSearchLoggingConfigInput", typeJson: "{\"union\":{\"types\":[{\"fqn\":\"cdktn.IResolvable\"},{\"collection\":{\"elementtype\":{\"fqn\":\"oci.opensearchOpensearchClusterPipeline.OpensearchOpensearchClusterPipelineLoggingConfigOpenSearchLoggingConfig\"},\"kind\":\"array\"}}]}}", isOptional: true)]
        public virtual object? OpenSearchLoggingConfigInput
        {
            get => GetInstanceProperty<object?>();
        }

        [JsiiOptional]
        [JsiiProperty(name: "internalValue", typeJson: "{\"fqn\":\"oci.opensearchOpensearchClusterPipeline.OpensearchOpensearchClusterPipelineLoggingConfig\"}", isOptional: true)]
        public virtual oci.OpensearchOpensearchClusterPipeline.IOpensearchOpensearchClusterPipelineLoggingConfig? InternalValue
        {
            get => GetInstanceProperty<oci.OpensearchOpensearchClusterPipeline.IOpensearchOpensearchClusterPipelineLoggingConfig?>();
            set => SetInstanceProperty(value);
        }
    }
}
