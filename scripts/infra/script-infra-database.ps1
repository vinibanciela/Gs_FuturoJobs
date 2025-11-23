az group create --name rg-futurojobs-database --location brazilsouth
az sql server create --resource-group rg-futurojobs-database --name sqlserver-futurojobs --admin-user admsql --admin-password "devops@FuturoJobs" --enable-public-network true --location brazilsouth
az sql db create --resource-group rg-futurojobs-database --server sqlserver-futurojobs --name futurojobsdb-prod --service-objective Basic --backup-storage-redundancy Local --zone-redundant false
az sql server firewall-rule create --resource-group rg-futurojobs-database --server sqlserver-futurojobs --name AllowAll --start-ip-address 0.0.0.0 --end-ip-address 255.255.255.255
az sql db show-connection-string -s sqlserver-futurojobs -n futurojobsdb-prod -c ado.net