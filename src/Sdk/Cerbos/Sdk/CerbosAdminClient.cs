// Copyright 2021-2026 Zenauth Ltd.
// SPDX-License-Identifier: Apache-2.0

using System.Threading;
using System.Threading.Tasks;
using Cerbos.Sdk.Request;
using Cerbos.Sdk.Response;
using Grpc.Core;

namespace Cerbos.Sdk
{
    /// <summary>
    /// CerbosClient provides a client implementation that communicates with the PDP.
    /// </summary>
    public sealed class CerbosAdminClient : ICerbosAdminClient
    {
        private Api.V1.Svc.CerbosAdminService.CerbosAdminServiceClient CerbosAdminServiceClient { get; }
        private readonly Metadata _metadata;

        public CerbosAdminClient(
            Api.V1.Svc.CerbosAdminService.CerbosAdminServiceClient cerbosAdminServiceClient,
            Metadata metadata = null
        )
        {
            CerbosAdminServiceClient = cerbosAdminServiceClient;
            _metadata = metadata;
        }

        public AddOrUpdatePolicyResponse AddOrUpdatePolicy(AddOrUpdatePolicyRequest request, Metadata headers = null)
        {
            return Utility.Rpc.Call(
                request.ToAddOrUpdatePolicyRequest(),
                (req) => new AddOrUpdatePolicyResponse(CerbosAdminServiceClient.AddOrUpdatePolicy(req, Utility.Metadata.Merge(_metadata, headers)))
            );
        }

        public Task<AddOrUpdatePolicyResponse> AddOrUpdatePolicyAsync(AddOrUpdatePolicyRequest request, Metadata headers = null, CancellationToken cancellationToken = default)
        {
            return Utility.Rpc.CallAsync(
                request.ToAddOrUpdatePolicyRequest(),
                async (req) => new AddOrUpdatePolicyResponse(
                    await CerbosAdminServiceClient
                        .AddOrUpdatePolicyAsync(req, headers: Utility.Metadata.Merge(_metadata, headers), cancellationToken: cancellationToken)
                        .ResponseAsync
                        .ConfigureAwait(false)
                ),
                cancellationToken
            );
        }

        public AddOrUpdateSchemaResponse AddOrUpdateSchema(AddOrUpdateSchemaRequest request, Metadata headers = null)
        {
            return Utility.Rpc.Call(
                request.ToAddOrUpdateSchemaRequest(),
                (req) => new AddOrUpdateSchemaResponse(CerbosAdminServiceClient.AddOrUpdateSchema(req, Utility.Metadata.Merge(_metadata, headers)))
            );
        }

        public Task<AddOrUpdateSchemaResponse> AddOrUpdateSchemaAsync(AddOrUpdateSchemaRequest request, Metadata headers = null, CancellationToken cancellationToken = default)
        {
            return Utility.Rpc.CallAsync(
                request.ToAddOrUpdateSchemaRequest(),
                async (req) => new AddOrUpdateSchemaResponse(
                    await CerbosAdminServiceClient
                        .AddOrUpdateSchemaAsync(req, headers: Utility.Metadata.Merge(_metadata, headers), cancellationToken: cancellationToken)
                        .ResponseAsync
                        .ConfigureAwait(false)
                ),
                cancellationToken
            );
        }

        public DeletePolicyResponse DeletePolicy(DeletePolicyRequest request, Metadata headers = null)
        {
            return Utility.Rpc.Call(
                request.ToDeletePolicyRequest(),
                (req) => new DeletePolicyResponse(CerbosAdminServiceClient.DeletePolicy(req, Utility.Metadata.Merge(_metadata, headers)))
            );
        }

        public Task<DeletePolicyResponse> DeletePolicyAsync(DeletePolicyRequest request, Metadata headers = null, CancellationToken cancellationToken = default)
        {
            return Utility.Rpc.CallAsync(
                request.ToDeletePolicyRequest(),
                async (req) => new DeletePolicyResponse(
                    await CerbosAdminServiceClient
                        .DeletePolicyAsync(req, headers: Utility.Metadata.Merge(_metadata, headers), cancellationToken: cancellationToken)
                        .ResponseAsync
                        .ConfigureAwait(false)
                ),
                cancellationToken
            );
        }

        public DeleteSchemaResponse DeleteSchema(DeleteSchemaRequest request, Metadata headers = null)
        {
            return Utility.Rpc.Call(
                request.ToDeleteSchemaRequest(),
                (req) => new DeleteSchemaResponse(CerbosAdminServiceClient.DeleteSchema(req, Utility.Metadata.Merge(_metadata, headers)))
            );
        }

        public Task<DeleteSchemaResponse> DeleteSchemaAsync(DeleteSchemaRequest request, Metadata headers = null, CancellationToken cancellationToken = default)
        {
            return Utility.Rpc.CallAsync(
                request.ToDeleteSchemaRequest(),
                async (req) => new DeleteSchemaResponse(
                    await CerbosAdminServiceClient
                        .DeleteSchemaAsync(req, headers: Utility.Metadata.Merge(_metadata, headers), cancellationToken: cancellationToken)
                        .ResponseAsync
                        .ConfigureAwait(false)
                ),
                cancellationToken
            );
        }

        public DisablePolicyResponse DisablePolicy(DisablePolicyRequest request, Metadata headers = null)
        {
            return Utility.Rpc.Call(
                request.ToDisablePolicyRequest(),
                (req) => new DisablePolicyResponse(CerbosAdminServiceClient.DisablePolicy(req, Utility.Metadata.Merge(_metadata, headers)))
            );
        }

        public Task<DisablePolicyResponse> DisablePolicyAsync(DisablePolicyRequest request, Metadata headers = null, CancellationToken cancellationToken = default)
        {
            return Utility.Rpc.CallAsync(
                request.ToDisablePolicyRequest(),
                async (req) => new DisablePolicyResponse(
                    await CerbosAdminServiceClient
                        .DisablePolicyAsync(req, headers: Utility.Metadata.Merge(_metadata, headers), cancellationToken: cancellationToken)
                        .ResponseAsync
                        .ConfigureAwait(false)
                ),
                cancellationToken
            );
        }

        public EnablePolicyResponse EnablePolicy(EnablePolicyRequest request, Metadata headers = null)
        {
            return Utility.Rpc.Call(
                request.ToEnablePolicyRequest(),
                (req) => new EnablePolicyResponse(CerbosAdminServiceClient.EnablePolicy(req, Utility.Metadata.Merge(_metadata, headers)))
            );
        }

        public Task<EnablePolicyResponse> EnablePolicyAsync(EnablePolicyRequest request, Metadata headers = null, CancellationToken cancellationToken = default)
        {
            return Utility.Rpc.CallAsync(
                request.ToEnablePolicyRequest(),
                async (req) => new EnablePolicyResponse(
                    await CerbosAdminServiceClient
                        .EnablePolicyAsync(req, headers: Utility.Metadata.Merge(_metadata, headers), cancellationToken: cancellationToken)
                        .ResponseAsync
                        .ConfigureAwait(false)
                ),
                cancellationToken
            );
        }

        public GetPolicyResponse GetPolicy(GetPolicyRequest request, Metadata headers = null)
        {
            return Utility.Rpc.Call(
                request.ToGetPolicyRequest(),
                (req) => new GetPolicyResponse(CerbosAdminServiceClient.GetPolicy(req, Utility.Metadata.Merge(_metadata, headers)))
            );
        }

        public Task<GetPolicyResponse> GetPolicyAsync(GetPolicyRequest request, Metadata headers = null, CancellationToken cancellationToken = default)
        {
            return Utility.Rpc.CallAsync(
                request.ToGetPolicyRequest(),
                async (req) => new GetPolicyResponse(
                    await CerbosAdminServiceClient
                        .GetPolicyAsync(req, headers: Utility.Metadata.Merge(_metadata, headers), cancellationToken: cancellationToken)
                        .ResponseAsync
                        .ConfigureAwait(false)
                ),
                cancellationToken
            );
        }

        public GetSchemaResponse GetSchema(GetSchemaRequest request, Metadata headers = null)
        {
            return Utility.Rpc.Call(
                request.ToGetSchemaRequest(),
                (req) => new GetSchemaResponse(CerbosAdminServiceClient.GetSchema(req, Utility.Metadata.Merge(_metadata, headers)))
            );
        }

        public Task<GetSchemaResponse> GetSchemaAsync(GetSchemaRequest request, Metadata headers = null, CancellationToken cancellationToken = default)
        {
            return Utility.Rpc.CallAsync(
                request.ToGetSchemaRequest(),
                async (req) => new GetSchemaResponse(
                    await CerbosAdminServiceClient
                        .GetSchemaAsync(req, headers: Utility.Metadata.Merge(_metadata, headers), cancellationToken: cancellationToken)
                        .ResponseAsync
                        .ConfigureAwait(false)
                ),
                cancellationToken
            );
        }

        public InspectPoliciesResponse InspectPolicies(InspectPoliciesRequest request, Metadata headers = null)
        {
            return Utility.Rpc.Call(
                request.ToInspectPoliciesRequest(),
                (req) => new InspectPoliciesResponse(CerbosAdminServiceClient.InspectPolicies(req, Utility.Metadata.Merge(_metadata, headers)))
            );
        }

        public Task<InspectPoliciesResponse> InspectPoliciesAsync(InspectPoliciesRequest request, Metadata headers = null, CancellationToken cancellationToken = default)
        {
            return Utility.Rpc.CallAsync(
                request.ToInspectPoliciesRequest(),
                async (req) => new InspectPoliciesResponse(
                    await CerbosAdminServiceClient
                        .InspectPoliciesAsync(req, headers: Utility.Metadata.Merge(_metadata, headers), cancellationToken: cancellationToken)
                        .ResponseAsync
                        .ConfigureAwait(false)
                ),
                cancellationToken
            );
        }

        public ListPoliciesResponse ListPolicies(ListPoliciesRequest request, Metadata headers = null)
        {
            return Utility.Rpc.Call(
                request.ToListPoliciesRequest(),
                (req) => new ListPoliciesResponse(CerbosAdminServiceClient.ListPolicies(req, Utility.Metadata.Merge(_metadata, headers)))
            );
        }

        public Task<ListPoliciesResponse> ListPoliciesAsync(ListPoliciesRequest request, Metadata headers = null, CancellationToken cancellationToken = default)
        {
            return Utility.Rpc.CallAsync(
                request.ToListPoliciesRequest(),
                async (req) => new ListPoliciesResponse(
                    await CerbosAdminServiceClient
                        .ListPoliciesAsync(req, headers: Utility.Metadata.Merge(_metadata, headers), cancellationToken: cancellationToken)
                        .ResponseAsync
                        .ConfigureAwait(false)
                ),
                cancellationToken
            );
        }

        public ListSchemasResponse ListSchemas(ListSchemasRequest request, Metadata headers = null)
        {
            return Utility.Rpc.Call(
                request.ToListSchemasRequest(),
                (req) => new ListSchemasResponse(CerbosAdminServiceClient.ListSchemas(req, Utility.Metadata.Merge(_metadata, headers)))
            );
        }

        public Task<ListSchemasResponse> ListSchemasAsync(ListSchemasRequest request, Metadata headers = null, CancellationToken cancellationToken = default)
        {
            return Utility.Rpc.CallAsync(
                request.ToListSchemasRequest(),
                async (req) => new ListSchemasResponse(
                    await CerbosAdminServiceClient
                        .ListSchemasAsync(req, headers: Utility.Metadata.Merge(_metadata, headers), cancellationToken: cancellationToken)
                        .ResponseAsync
                        .ConfigureAwait(false)
                ),
                cancellationToken
            );
        }

        public PurgeStoreRevisionsResponse PurgeStoreRevisions(PurgeStoreRevisionsRequest request, Metadata headers = null)
        {
            return Utility.Rpc.Call(
                request.ToPurgeStoreRevisionsRequest(),
                (req) => new PurgeStoreRevisionsResponse(CerbosAdminServiceClient.PurgeStoreRevisions(req, Utility.Metadata.Merge(_metadata, headers)))
            );
        }

        public Task<PurgeStoreRevisionsResponse> PurgeStoreRevisionsAsync(PurgeStoreRevisionsRequest request, Metadata headers = null, CancellationToken cancellationToken = default)
        {
            return Utility.Rpc.CallAsync(
                request.ToPurgeStoreRevisionsRequest(),
                async (req) => new PurgeStoreRevisionsResponse(
                    await CerbosAdminServiceClient
                        .PurgeStoreRevisionsAsync(req, headers: Utility.Metadata.Merge(_metadata, headers), cancellationToken: cancellationToken)
                        .ResponseAsync
                        .ConfigureAwait(false)
                ),
                cancellationToken
            );
        }

        public ReloadStoreResponse ReloadStore(ReloadStoreRequest request, Metadata headers = null)
        {
            return Utility.Rpc.Call(
                request.ToReloadStoreRequest(),
                (req) => new ReloadStoreResponse(CerbosAdminServiceClient.ReloadStore(req, Utility.Metadata.Merge(_metadata, headers)))
            );
        }

        public Task<ReloadStoreResponse> ReloadStoreAsync(ReloadStoreRequest request, Metadata headers = null, CancellationToken cancellationToken = default)
        {
            return Utility.Rpc.CallAsync(
                request.ToReloadStoreRequest(),
                async (req) => new ReloadStoreResponse(
                    await CerbosAdminServiceClient
                        .ReloadStoreAsync(req, headers: Utility.Metadata.Merge(_metadata, headers), cancellationToken: cancellationToken)
                        .ResponseAsync
                        .ConfigureAwait(false)
                ),
                cancellationToken
            );
        }
    }
}
