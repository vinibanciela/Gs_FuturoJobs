az provider register --namespace Microsoft.Web
az group create --name rg-futurojobs-app --location brazilsouth
az appservice plan create --name plan-futurojobs-app --resource-group rg-futurojobs-app --location brazilsouth --is-linux --sku B1
az --% webapp create --resource-group rg-futurojobs-app --plan plan-futurojobs-app --name app-futurojobs --runtime "DOTNETCORE|8.0"
