// Copyright 2021-2026 Zenauth Ltd.
// SPDX-License-Identifier: Apache-2.0

using System;
using System.Threading;
using System.Threading.Tasks;
using Google.Protobuf;
using Grpc.Core;

namespace Cerbos.Sdk.Utility
{
    public static class Rpc
    {
        private static ProtoValidate.Validator _validator;

        public static TResponse Call<TRequest, TResponse>(
            TRequest request,
            Func<TRequest, TResponse> op
        ) where TRequest : IMessage
        {
            Validate(request);
            return op(request);
        }

        public static async Task<TResponse> CallAsync<TRequest, TResponse>(
            TRequest request,
            Func<TRequest, Task<TResponse>> op,
            CancellationToken cancellationToken = default
        ) where TRequest : IMessage
        {
            cancellationToken.ThrowIfCancellationRequested();
            Validate(request);

            try
            {
                return await op(request).ConfigureAwait(false);
            }
            catch (RpcException e) when (e.StatusCode == StatusCode.Cancelled && cancellationToken.IsCancellationRequested)
            {
                throw new OperationCanceledException(e.Status.Detail, e, cancellationToken);
            }
        }

        private static void Validate(IMessage message)
        {
            if (_validator == null)
            {
                _validator = new ProtoValidate.Validator(new ProtoValidate.ValidatorOptions() { PreLoadDescriptors = true });
            }

            var validationResult = _validator.Validate(message, false);
            if (!validationResult.IsSuccess)
            {
                throw new ArgumentException(validationResult.ToString());
            }
        }
    }
}
