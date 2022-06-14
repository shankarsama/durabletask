//  ----------------------------------------------------------------------------------
//  Copyright Microsoft Corporation
//  Licensed under the Apache License, Version 2.0 (the "License");
//  you may not use this file except in compliance with the License.
//  You may obtain a copy of the License at
//  http://www.apache.org/licenses/LICENSE-2.0
//  Unless required by applicable law or agreed to in writing, software
//  distributed under the License is distributed on an "AS IS" BASIS,
//  WITHOUT WARRANTIES OR CONDITIONS OF ANY KIND, either express or implied.
//  See the License for the specific language governing permissions and
//  limitations under the License.
//  ----------------------------------------------------------------------------------

namespace DurableTask.AzureServiceFabric
{
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using System.Threading.Tasks;

    using DurableTask.Core;
    using DurableTask.Core.Serializing;
    using DurableTask.AzureServiceFabric.Stores;
    using Microsoft.ServiceFabric.Data;
    using Newtonsoft.Json;
    using DurableTask.Core.Query;
    using System.Threading;

    internal class FabricOrchestrationServiceQueryClient : IOrchestrationServiceQueryClient
    {
        readonly IReliableStateManager stateManager;
        readonly SessionProvider orchestrationProvider;
        readonly JsonDataConverter FormattingConverter = new JsonDataConverter(new JsonSerializerSettings() { Formatting = Formatting.Indented });

        public FabricOrchestrationServiceQueryClient(IReliableStateManager stateManager, SessionProvider orchestrationProvider, IFabricOrchestrationServiceInstanceStore instanceStore)
        {
            this.stateManager = stateManager ?? throw new ArgumentNullException(nameof(stateManager));
            this.orchestrationProvider = orchestrationProvider ?? throw new ArgumentNullException(nameof(orchestrationProvider));
        }

        async Task<IEnumerable<OrchestrationInstance>> GetRunningOrchestrationsAsync(CancellationToken cancellationToken)
        {
            var sessions = await this.orchestrationProvider.GetSessions();
            return sessions.Select(s => s.SessionId);
        }

        public async Task<OrchestrationQueryResult> GetOrchestrationWithQueryAsync(OrchestrationQuery query, CancellationToken cancellationToken)
        {
            if (query == null)
            {
                throw new ArgumentNullException("query");
            }

            // CancellationToken check
            cancellationToken.ThrowIfCancellationRequested();

            List<OrchestrationState> OrchestrationStates = new List<OrchestrationState>();

            if (query.RuntimeStatus?.Any(r => r == OrchestrationStatus.Pending || r == OrchestrationStatus.Running) == true)
            {
                var sessions = await this.orchestrationProvider.GetSessions();
                OrchestrationStates.AddRange(sessions.Select(s => new OrchestrationState() { OrchestrationInstance = s.SessionId }));
            }

            if (query.RuntimeStatus?.Any(r => r == OrchestrationStatus.Pending || r == OrchestrationStatus.Running) == true)
            {
                var sessions = await this.orchestrationProvider.GetSessions();
                OrchestrationStates.AddRange(sessions.Select(s => new OrchestrationState() { OrchestrationInstance = s.SessionId }));
            }

            return new OrchestrationQueryResult(OrchestrationStates, null);
        }
    }
}
