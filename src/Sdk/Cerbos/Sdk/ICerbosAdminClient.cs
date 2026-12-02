// Copyright 2021-2026 Zenauth Ltd.
// SPDX-License-Identifier: Apache-2.0

using System.Threading;
using System.Threading.Tasks;
using Grpc.Core;
using Cerbos.Sdk.Request;
using Cerbos.Sdk.Response;

namespace Cerbos.Sdk
{
    public interface ICerbosAdminClient
    {
        AddOrUpdatePolicyResponse AddOrUpdatePolicy(AddOrUpdatePolicyRequest request, Metadata headers = null);
        Task<AddOrUpdatePolicyResponse> AddOrUpdatePolicyAsync(AddOrUpdatePolicyRequest request, Metadata headers = null, CancellationToken cancellationToken = default);
        AddOrUpdateSchemaResponse AddOrUpdateSchema(AddOrUpdateSchemaRequest request, Metadata headers = null);
        Task<AddOrUpdateSchemaResponse> AddOrUpdateSchemaAsync(AddOrUpdateSchemaRequest request, Metadata headers = null, CancellationToken cancellationToken = default);
        DeletePolicyResponse DeletePolicy(DeletePolicyRequest request, Metadata headers = null);
        Task<DeletePolicyResponse> DeletePolicyAsync(DeletePolicyRequest request, Metadata headers = null, CancellationToken cancellationToken = default);
        DeleteSchemaResponse DeleteSchema(DeleteSchemaRequest request, Metadata headers = null);
        Task<DeleteSchemaResponse> DeleteSchemaAsync(DeleteSchemaRequest request, Metadata headers = null, CancellationToken cancellationToken = default);
        DisablePolicyResponse DisablePolicy(DisablePolicyRequest request, Metadata headers = null);
        Task<DisablePolicyResponse> DisablePolicyAsync(DisablePolicyRequest request, Metadata headers = null, CancellationToken cancellationToken = default);
        EnablePolicyResponse EnablePolicy(EnablePolicyRequest request, Metadata headers = null);
        Task<EnablePolicyResponse> EnablePolicyAsync(EnablePolicyRequest request, Metadata headers = null, CancellationToken cancellationToken = default);
        GetPolicyResponse GetPolicy(GetPolicyRequest request, Metadata headers = null);
        Task<GetPolicyResponse> GetPolicyAsync(GetPolicyRequest request, Metadata headers = null, CancellationToken cancellationToken = default);
        GetSchemaResponse GetSchema(GetSchemaRequest request, Metadata headers = null);
        Task<GetSchemaResponse> GetSchemaAsync(GetSchemaRequest request, Metadata headers = null, CancellationToken cancellationToken = default);
        InspectPoliciesResponse InspectPolicies(InspectPoliciesRequest request, Metadata headers = null);
        Task<InspectPoliciesResponse> InspectPoliciesAsync(InspectPoliciesRequest request, Metadata headers = null, CancellationToken cancellationToken = default);
        ListPoliciesResponse ListPolicies(ListPoliciesRequest request, Metadata headers = null);
        Task<ListPoliciesResponse> ListPoliciesAsync(ListPoliciesRequest request, Metadata headers = null, CancellationToken cancellationToken = default);
        ListSchemasResponse ListSchemas(ListSchemasRequest request, Metadata headers = null);
        Task<ListSchemasResponse> ListSchemasAsync(ListSchemasRequest request, Metadata headers = null, CancellationToken cancellationToken = default);
        PurgeStoreRevisionsResponse PurgeStoreRevisions(PurgeStoreRevisionsRequest request, Metadata headers = null);
        Task<PurgeStoreRevisionsResponse> PurgeStoreRevisionsAsync(PurgeStoreRevisionsRequest request, Metadata headers = null, CancellationToken cancellationToken = default);
        ReloadStoreResponse ReloadStore(ReloadStoreRequest request, Metadata headers = null);
        Task<ReloadStoreResponse> ReloadStoreAsync(ReloadStoreRequest request, Metadata headers = null, CancellationToken cancellationToken = default);
    }
}