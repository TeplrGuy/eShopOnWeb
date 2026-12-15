param appConfigurationName string
param principalId string

// Built-in role: "App Configuration Data Reader" - read-only access to key-values, sufficient
// for the application to resolve its non-secret settings at startup via Managed Identity.
var appConfigurationDataReaderRoleId = '516239f1-63e1-4d78-a4de-a74fb236a071'

resource appConfiguration 'Microsoft.AppConfiguration/configurationStores@2023-03-01' existing = {
  name: appConfigurationName
}

resource appConfigurationDataReaderRoleAssignment 'Microsoft.Authorization/roleAssignments@2022-04-01' = if (!empty(principalId)) {
  name: guid(appConfiguration.id, principalId, appConfigurationDataReaderRoleId)
  scope: appConfiguration
  properties: {
    principalId: principalId
    roleDefinitionId: subscriptionResourceId('Microsoft.Authorization/roleDefinitions', appConfigurationDataReaderRoleId)
    principalType: 'ServicePrincipal'
  }
}
