namespace ShopGateway.Application.EndpointsSettings
{
    public interface IEndpoint
    {
        public void MapEndpoint(IEndpointRouteBuilder app);
    }
}
