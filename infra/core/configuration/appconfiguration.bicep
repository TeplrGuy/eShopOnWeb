param name string
param location string = resourceGroup().location
param tags object = {}

@allowed([ 'free', 'standard' ])
param sku string = 'standard'

// Non-secret application settings (base URLs, catalog base URL, etc.) are read by the
// application via Managed Identity (DefaultAzureCredential) - no connection string/access key
// is ever issued or stored in app configuration.
resource appConfiguration 'Microsoft.AppConfiguration/configurationStores@2023-03-01' = {
  name: name
  location: location
  tags: tags
  sku: {
    name: sku
  }
  properties: {
    disableLocalAuth: true
  }
}

output endpoint string = appConfiguration.properties.endpoint
output name string = appConfiguration.name
