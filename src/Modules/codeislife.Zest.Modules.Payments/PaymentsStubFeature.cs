using codeislife.Zest.Core.Features;
using Microsoft.Extensions.DependencyInjection;

namespace codeislife.Zest.Modules.Payments;

/// <summary>
/// PaymentModule stub — <see cref="ProviderId"/> = stub; canlı ödeme yok.
/// </summary>
public sealed class PaymentsStubFeature : ZestPaymentModuleBase
{
    public override string ProviderId => "stub";

    public override string DisplayName => "Stub ödeme";

    public override IReadOnlyList<string> Capabilities { get; } =
        ["manual", "invoice-stub"];

    public override void ConfigureServices(IServiceCollection services)
    {
        services.AddSingleton(this);
        services.AddSingleton<IZestPaymentModule>(this);
    }
}
