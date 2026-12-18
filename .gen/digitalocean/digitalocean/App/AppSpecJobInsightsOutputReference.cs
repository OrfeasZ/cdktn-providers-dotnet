using Amazon.JSII.Runtime.Deputy;

#pragma warning disable CS0672,CS0809,CS1591

namespace digitalocean.App
{
    [JsiiClass(nativeType: typeof(digitalocean.App.AppSpecJobInsightsOutputReference), fullyQualifiedName: "digitalocean.app.AppSpecJobInsightsOutputReference", parametersJson: "[{\"docs\":{\"summary\":\"The parent resource.\"},\"name\":\"terraformResource\",\"type\":{\"fqn\":\"cdktn.IInterpolatingParent\"}},{\"docs\":{\"summary\":\"The attribute on the parent resource this class is referencing.\"},\"name\":\"terraformAttribute\",\"type\":{\"primitive\":\"string\"}}]")]
    public class AppSpecJobInsightsOutputReference : Io.Cdktn.ComplexObject
    {
        /// <param name="terraformResource">The parent resource.</param>
        /// <param name="terraformAttribute">The attribute on the parent resource this class is referencing.</param>
        public AppSpecJobInsightsOutputReference(Io.Cdktn.IInterpolatingParent terraformResource, string terraformAttribute): base(_MakeDeputyProps(terraformResource, terraformAttribute))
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
        protected AppSpecJobInsightsOutputReference(ByRefValue reference): base(reference)
        {
        }

        /// <summary>Used by jsii to construct an instance of this class from DeputyProps</summary>
        /// <param name="props">The deputy props</param>
        [System.ComponentModel.EditorBrowsable(System.ComponentModel.EditorBrowsableState.Never)]
        protected AppSpecJobInsightsOutputReference(DeputyProps props): base(props)
        {
        }

        [JsiiMethod(name: "putLogs", parametersJson: "[{\"name\":\"value\",\"type\":{\"fqn\":\"digitalocean.app.AppSpecJobInsightsLogs\"}}]")]
        public virtual void PutLogs(digitalocean.App.IAppSpecJobInsightsLogs @value)
        {
            InvokeInstanceVoidMethod(new System.Type[]{typeof(digitalocean.App.IAppSpecJobInsightsLogs)}, new object[]{@value});
        }

        [JsiiMethod(name: "resetLogs")]
        public virtual void ResetLogs()
        {
            InvokeInstanceVoidMethod(new System.Type[]{}, new object[]{});
        }

        [JsiiProperty(name: "logs", typeJson: "{\"fqn\":\"digitalocean.app.AppSpecJobInsightsLogsOutputReference\"}")]
        public virtual digitalocean.App.AppSpecJobInsightsLogsOutputReference Logs
        {
            get => GetInstanceProperty<digitalocean.App.AppSpecJobInsightsLogsOutputReference>()!;
        }

        [JsiiOptional]
        [JsiiProperty(name: "logsInput", typeJson: "{\"fqn\":\"digitalocean.app.AppSpecJobInsightsLogs\"}", isOptional: true)]
        public virtual digitalocean.App.IAppSpecJobInsightsLogs? LogsInput
        {
            get => GetInstanceProperty<digitalocean.App.IAppSpecJobInsightsLogs?>();
        }

        [JsiiOptional]
        [JsiiProperty(name: "internalValue", typeJson: "{\"fqn\":\"digitalocean.app.AppSpecJobInsights\"}", isOptional: true)]
        public virtual digitalocean.App.IAppSpecJobInsights? InternalValue
        {
            get => GetInstanceProperty<digitalocean.App.IAppSpecJobInsights?>();
            set => SetInstanceProperty(value);
        }
    }
}
