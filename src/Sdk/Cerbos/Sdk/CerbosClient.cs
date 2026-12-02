// Copyright 2021-2026 Zenauth Ltd.
// SPDX-License-Identifier: Apache-2.0

using System.Threading;
using System.Threading.Tasks;
using Cerbos.Sdk.Builder;
using Cerbos.Sdk.Response;
using Grpc.Core;

namespace Cerbos.Sdk
{
    /// <summary>
    /// CerbosClient provides a client implementation that communicates with the PDP.
    /// </summary>
    public sealed class CerbosClient : ICerbosClient
    {
        private Api.V1.Svc.CerbosService.CerbosServiceClient CerbosServiceClient { get; }
        private Grpc.Health.V1.Health.HealthClient HealthClient { get; }
        private readonly Metadata _metadata;

        public CerbosClient(
            Api.V1.Svc.CerbosService.CerbosServiceClient cerbosServiceClient,
            Grpc.Health.V1.Health.HealthClient healthClient,
            Metadata metadata = null
        )
        {
            CerbosServiceClient = cerbosServiceClient;
            HealthClient = healthClient;
            _metadata = metadata;
        }

        /// <summary>
        /// Send a request consisting of the service name to see if the service is up and running.
        /// </summary>
        public HealthCheckResponse CheckHealth(HealthCheckRequest request, Metadata headers = null)
        {
            try
            {
                return Utility.Rpc.Call(
                    request.ToHealthCheckRequest(),
                    (req) => new HealthCheckResponse(HealthClient.Check(req, Utility.Metadata.Merge(_metadata, headers)))
                );
            }
            catch (RpcException e) when (e.StatusCode == StatusCode.NotFound && request.Service == HealthCheckRequest.Types.Service.Admin)
            {
                return new HealthCheckResponse(HealthCheckResponse.Types.ServiceStatus.Disabled);
            }
        }

        /// <summary>
        /// Send an async request consisting of the service name to see if the service is up and running.
        /// </summary>
        public async Task<HealthCheckResponse> CheckHealthAsync(HealthCheckRequest request, Metadata headers = null, CancellationToken cancellationToken = default)
        {
            try
            {
                return await Utility.Rpc.CallAsync(
                    request.ToHealthCheckRequest(),
                    async (req) => new HealthCheckResponse(
                        await HealthClient
                            .CheckAsync(req, headers: Utility.Metadata.Merge(_metadata, headers), cancellationToken: cancellationToken)
                            .ResponseAsync
                            .ConfigureAwait(false)
                    ),
                    cancellationToken
                ).ConfigureAwait(false);
            }
            catch (RpcException e) when (e.StatusCode == StatusCode.NotFound && request.Service == HealthCheckRequest.Types.Service.Admin)
            {
                return new HealthCheckResponse(HealthCheckResponse.Types.ServiceStatus.Disabled);
            }
        }

        /// <summary>
        /// Send a request consisting of a principal, resource(s) & action(s) to see if the principal is authorized to do the action(s) on the resource(s).
        /// </summary>
        public CheckResourcesResponse CheckResources(CheckResourcesRequest request, Metadata headers = null)
        {
            return Utility.Rpc.Call(
                request.ToCheckResourcesRequest(),
                (req) => new CheckResourcesResponse(CerbosServiceClient.CheckResources(req, Utility.Metadata.Merge(_metadata, headers)))
            );
        }

        /// <summary>
        /// Send an async request consisting of a principal, resource(s) & action(s) to see if the principal is authorized to do the action(s) on the resource(s).
        /// </summary>
        public Task<CheckResourcesResponse> CheckResourcesAsync(CheckResourcesRequest request, Metadata headers = null, CancellationToken cancellationToken = default)
        {
            return Utility.Rpc.CallAsync(
                request.ToCheckResourcesRequest(),
                async (req) => new CheckResourcesResponse(
                    await CerbosServiceClient
                        .CheckResourcesAsync(req, headers: Utility.Metadata.Merge(_metadata, headers), cancellationToken: cancellationToken)
                        .ResponseAsync
                        .ConfigureAwait(false)
                ),
                cancellationToken
            );
        }

        /// <summary>
        /// Obtain a query plan for performing the given action on the given resource kind.
        /// </summary>
        public PlanResourcesResponse PlanResources(PlanResourcesRequest request, Metadata headers = null)
        {
            return Utility.Rpc.Call(
                request.ToPlanResourcesRequest(),
                (req) => new PlanResourcesResponse(CerbosServiceClient.PlanResources(req, Utility.Metadata.Merge(_metadata, headers)))
            );
        }

        /// <summary>
        /// Obtain a query plan for performing the given action on the given resource kind.
        /// </summary>
        public Task<PlanResourcesResponse> PlanResourcesAsync(PlanResourcesRequest request, Metadata headers = null, CancellationToken cancellationToken = default)
        {
            return Utility.Rpc.CallAsync(
                request.ToPlanResourcesRequest(),
                async (req) => new PlanResourcesResponse(
                    await CerbosServiceClient
                        .PlanResourcesAsync(req, headers: Utility.Metadata.Merge(_metadata, headers), cancellationToken: cancellationToken)
                        .ResponseAsync
                        .ConfigureAwait(false)
                ),
                cancellationToken
            );
        }
    }
}