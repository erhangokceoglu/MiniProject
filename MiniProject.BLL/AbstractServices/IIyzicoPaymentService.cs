namespace MiniProject.BLL.AbstractServices;

public interface IIyzicoPaymentService
{
    Task<bool> ProcessPaymentAsync(Guid userId, Guid courseId, decimal amount, string paymentMethodNonce, CancellationToken cancellationToken = default);
}