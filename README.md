# NTon

NTon is a set of .NET libraries for working with the TON blockchain. The repository targets .NET 10 and includes the core library, wallet and token support, DNS, DEX integrations, and TON API clients.

## Community

- News and updates: [Telegram channel](https://t.me/nton_sdk)
- Chat and support: [Telegram chat](https://t.me/nton_sdk_chat)

## NuGet packages

You can choose one or more packages to install:

| Package | Description |
| --- | --- |
| `NTon` | Core TON primitives and data structures |
| `NTon.Wallets` | TON wallet support |
| `NTon.Jetton` | Jetton and pTON support |
| `NTon.NFT` | NFT support |
| `NTon.DNS` | [TON DNS](https://dns.ton.org/) resolution |
| `NTon.DNS.Domain` | TON DNS domain support |
| `NTon.Dex.DeDust` | [DeDust](https://dedust.io/) integration |
| `NTon.Dex.StonFi` | [STON.fi](https://app.ston.fi/) integration |
| `NTon.TonClient.TonCenter` | [TON Center](https://toncenter.com) client |
| `NTon.TonClient.TonConsole` | [TON Console](https://tonapi.io/) client |
| `NTon.TonClient.TonStream` | [TON Stream](https://tonstream.io/) client |

## Usage

Usage examples can be found in the `examples` folder.

## Requirements

- .NET 10 SDK or later
- Applications targeting `net10.0` or later

## Build and test

Install the .NET 10 SDK, then run from the repository root:

```shell
dotnet test --solution src/DotNetTon.sln --configuration Release
```

## Development branch

The `dev` branch in this repository contains projects that do not yet have a stable version and may not work correctly.

## Donation

Support development: [UQAI84AbmjACEkKdgdKBiQ1E9JziXyWQOD5k9rPNELtFWkGx](https://gram.org/address/UQAI84AbmjACEkKdgdKBiQ1E9JziXyWQOD5k9rPNELtFWkGx)

## License

This project is licensed under the [LGPL 2.0](LICENSE).
