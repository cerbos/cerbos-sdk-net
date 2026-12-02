// Copyright 2021-2026 Zenauth Ltd.
// SPDX-License-Identifier: Apache-2.0

using System.Threading;
using System.Threading.Tasks;
using Cerbos.Api.Cloud.V1.Store;
using Grpc.Core;

namespace Cerbos.Sdk.Cloud.V1.Store
{
    public interface IStoreClient
    {
        GetFilesResponse GetFiles(GetFilesRequest request);
        Task<GetFilesResponse> GetFilesAsync(GetFilesRequest request, CancellationToken cancellationToken = default);
        ListFilesResponse ListFiles(ListFilesRequest request);
        Task<ListFilesResponse> ListFilesAsync(ListFilesRequest request, CancellationToken cancellationToken = default);
        ModifyFilesResponse ModifyFiles(ModifyFilesRequest request);
        Task<ModifyFilesResponse> ModifyFilesAsync(ModifyFilesRequest request, CancellationToken cancellationToken = default);
        ReplaceFilesResponse ReplaceFiles(ReplaceFilesRequest request);
        Task<ReplaceFilesResponse> ReplaceFilesAsync(ReplaceFilesRequest request, CancellationToken cancellationToken = default);
    }

    /// <summary>
    /// StoreClient provides a client implementation that communicates with the Cerbos Hub Store Service.
    /// </summary>
    /// 
    public sealed class StoreClient : IStoreClient
    {
        private CerbosStoreService.CerbosStoreServiceClient Client { get; }

        public StoreClient(CerbosStoreService.CerbosStoreServiceClient storeServiceClient)
        {
            Client = storeServiceClient;
        }

        public GetFilesResponse GetFiles(GetFilesRequest request)
        {
            try
            {
                return Resilience.Pipeline.Execute(() =>
                {
                    return Utility.Rpc.Call(
                        request.ToGetFilesRequest(),
                        (req) => new GetFilesResponse(Client.GetFiles(req))
                    );
                });
            }
            catch (RpcException e)
            {
                ErrorDetailException.FromTrailers(e.Message, e.Trailers);
                throw;
            }
        }

        public async Task<GetFilesResponse> GetFilesAsync(GetFilesRequest request, CancellationToken cancellationToken = default)
        {
            try
            {
                return await Resilience.Pipeline.ExecuteAsync(
                    async (token) => await Utility.Rpc.CallAsync(
                        request.ToGetFilesRequest(),
                        async (req) => new GetFilesResponse(
                            await Client
                                .GetFilesAsync(req, cancellationToken: token)
                                .ResponseAsync
                                .ConfigureAwait(false)
                        ),
                        token
                    ).ConfigureAwait(false),
                    cancellationToken
                ).ConfigureAwait(false);
            }
            catch (RpcException e)
            {
                ErrorDetailException.FromTrailers(e.Message, e.Trailers);
                throw;
            }
        }

        public ListFilesResponse ListFiles(ListFilesRequest request)
        {
            try
            {
                return Resilience.Pipeline.Execute(() =>
                {
                    return Utility.Rpc.Call(
                        request.ToListFilesRequest(),
                        (req) => new ListFilesResponse(Client.ListFiles(req))
                    );
                });
            }
            catch (RpcException e)
            {
                ErrorDetailException.FromTrailers(e.Message, e.Trailers);
                throw;
            }
        }

        public async Task<ListFilesResponse> ListFilesAsync(ListFilesRequest request, CancellationToken cancellationToken = default)
        {
            try
            {
                return await Resilience.Pipeline.ExecuteAsync(
                    async (token) => await Utility.Rpc.CallAsync(
                        request.ToListFilesRequest(),
                        async (req) => new ListFilesResponse(
                            await Client
                                .ListFilesAsync(req, cancellationToken: token)
                                .ResponseAsync
                                .ConfigureAwait(false)
                        ),
                        token
                    ).ConfigureAwait(false),
                    cancellationToken
                ).ConfigureAwait(false);
            }
            catch (RpcException e)
            {
                ErrorDetailException.FromTrailers(e.Message, e.Trailers);
                throw;
            }
        }

        public ModifyFilesResponse ModifyFiles(ModifyFilesRequest request)
        {
            try
            {
                return Resilience.Pipeline.Execute(() =>
                {
                    return Utility.Rpc.Call(
                        request.ToModifyFilesRequest(),
                        (req) => new ModifyFilesResponse(Client.ModifyFiles(req))
                    );
                });
            }
            catch (RpcException e)
            {
                ErrorDetailException.FromTrailers(e.Message, e.Trailers);
                throw;
            }
        }

        public async Task<ModifyFilesResponse> ModifyFilesAsync(ModifyFilesRequest request, CancellationToken cancellationToken = default)
        {
            try
            {
                return await Resilience.Pipeline.ExecuteAsync(
                    async (token) => await Utility.Rpc.CallAsync(
                        request.ToModifyFilesRequest(),
                        async (req) => new ModifyFilesResponse(
                            await Client
                                .ModifyFilesAsync(req, cancellationToken: token)
                                .ResponseAsync
                                .ConfigureAwait(false)
                        ),
                        token
                    ).ConfigureAwait(false),
                    cancellationToken
                ).ConfigureAwait(false);
            }
            catch (RpcException e)
            {
                ErrorDetailException.FromTrailers(e.Message, e.Trailers);
                throw;
            }
        }

        public ReplaceFilesResponse ReplaceFiles(ReplaceFilesRequest request)
        {
            try
            {
                return Resilience.Pipeline.Execute(() =>
                {
                    return Utility.Rpc.Call(
                        request.ToReplaceFilesRequest(),
                        (req) => new ReplaceFilesResponse(Client.ReplaceFiles(req))
                    );
                });
            }
            catch (RpcException e)
            {
                ErrorDetailException.FromTrailers(e.Message, e.Trailers);
                throw;
            }
        }

        public async Task<ReplaceFilesResponse> ReplaceFilesAsync(ReplaceFilesRequest request, CancellationToken cancellationToken = default)
        {
            try
            {
                return await Resilience.Pipeline.ExecuteAsync(
                    async (token) => await Utility.Rpc.CallAsync(
                        request.ToReplaceFilesRequest(),
                        async (req) => new ReplaceFilesResponse(
                            await Client
                                .ReplaceFilesAsync(req, cancellationToken: token)
                                .ResponseAsync
                                .ConfigureAwait(false)
                        ),
                        token
                    ).ConfigureAwait(false),
                    cancellationToken
                ).ConfigureAwait(false);
            }
            catch (RpcException e)
            {
                ErrorDetailException.FromTrailers(e.Message, e.Trailers);
                throw;
            }
        }
    }
}
