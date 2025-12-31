# install
### .Net
```
wget https://packages.microsoft.com/config/ubuntu/20.04/packages-microsoft-prod.deb -O packages-microsoft-prod.deb
sudo dpkg -i packages-microsoft-prod.deb
rm packages-microsoft-prod.deb

```

### SDK install
```
sudo apt update
sudo apt upgrade
sudo apt install -y apt-transport-https
sudo apt update
sudo apt install -y dotnet-sdk-9.0
sudo apt install -y aspnetcore-runtime-9.0
```

### version
```
dotnet --version
dotnet --list-sdks
dotnet --list-runtimes
```