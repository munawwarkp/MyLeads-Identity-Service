using MyLeads.Identity.Application.Dtos;
using MyLeads.Identity.Application.Interfaces;
using System;
using System.Collections.Generic;
using System.Net.Http.Json;
using System.Text;

namespace MyLeads.Identity.Infrastructure.Services
{
    public class TenantServiceClient(HttpClient httpClient) : ITenantServiceClient
    {
        public async Task<TenantCompanyResponse> CreateCompanyAsync(
            TenantCompanyRequest request, 
            CancellationToken cancellationToken = default)
        {
            var response = await httpClient.PostAsJsonAsync(
                "/api/Company",
                request,
                cancellationToken
                );

            //unsuccesfull http status, throw exception
            response.EnsureSuccessStatusCode();

            var res = await response.Content.ReadFromJsonAsync<TenantCompanyResponse>(
                cancellationToken: cancellationToken);

            return res ?? throw new InvalidOperationException(
                "Tenant Service returns an empty response.");
        }


        public async Task<TenantCompanyResponse?> GetCompanyByIdAsync(
    Guid companyId,
    CancellationToken cancellationToken = default)
        {
            var response = await httpClient.GetAsync(
                $"/api/Company/{companyId}",
                cancellationToken);

            if (response.StatusCode == System.Net.HttpStatusCode.NotFound)
            {
                return null;
            }

            response.EnsureSuccessStatusCode();

            return await response.Content.ReadFromJsonAsync<TenantCompanyResponse>(
                cancellationToken: cancellationToken);
        }
    }
}
