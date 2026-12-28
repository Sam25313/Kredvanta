# M-Pesa loan disbursements (Daraja B2C)

Kredvanta sends M-Pesa payouts through Safaricom Daraja B2C. A payout is saved as pending first; the loan becomes active only after the authenticated Safaricom result callback confirms success. A rejected payout can be retried from the disbursement queue. A timeout or ambiguous network response remains pending and must be reconciled with Safaricom before retrying to avoid duplicate payouts.

## Sandbox setup

1. Create a Daraja sandbox app with the B2C API enabled and obtain its consumer key and secret.
2. Configure these values using user-secrets locally or environment variables in the deployed environment. Do not commit credentials or the security credential.

```powershell
dotnet user-secrets set "Mpesa:Environment" "Sandbox"
dotnet user-secrets set "Mpesa:ConsumerKey" "<sandbox-consumer-key>"
dotnet user-secrets set "Mpesa:ConsumerSecret" "<sandbox-consumer-secret>"
dotnet user-secrets set "Mpesa:BusinessShortCode" "<sandbox-short-code>"
dotnet user-secrets set "Mpesa:InitiatorName" "<sandbox-initiator-name>"
dotnet user-secrets set "Mpesa:SecurityCredential" "<daraja-encrypted-security-credential>"
dotnet user-secrets set "Mpesa:CommandId" "BusinessPayment"
dotnet user-secrets set "Mpesa:CallbackToken" "<at-least-32-character-random-token>"
dotnet user-secrets set "Mpesa:ResultUrl" "https://<public-host>/integrations/mpesa/result"
dotnet user-secrets set "Mpesa:TimeoutUrl" "https://<public-host>/integrations/mpesa/timeout"
```

For environment-variable deployment, use the equivalent `Mpesa__Environment`, `Mpesa__ConsumerKey`, `Mpesa__ConsumerSecret`, `Mpesa__BusinessShortCode`, `Mpesa__InitiatorName`, `Mpesa__SecurityCredential`, `Mpesa__CommandId`, `Mpesa__CallbackToken`, `Mpesa__ResultUrl`, and `Mpesa__TimeoutUrl` variables.

The callback URLs must be publicly reachable over HTTPS and registered with Daraja. Set a high-entropy `Mpesa:CallbackToken` of at least 32 characters and keep it private. The application adds this token to each callback URL and validates it in constant time. Safaricom must be able to reach the result endpoint; don't put it behind interactive authentication or a CSRF check.

3. If the EF command-line tool is not installed, install the version matching the project:

```powershell
dotnet tool install --global dotnet-ef --version 10.0.14
```

Then apply the database migration from the repository root:

```powershell
dotnet ef database update --project Kredvanta\Kredvanta.csproj
```

4. In staff management, assign the **Disbursement officer** preset to the staff member responsible for payouts. The role is seeded automatically. This role can access the disbursement queue but not the repayment workspace; Finance Officer remains responsible for repayments and reversals.
5. In sandbox, test accepted, failed, duplicate, and timeout callbacks before configuring a production Daraja app. The borrower must have a valid Kenyan mobile number, and M-Pesa payouts must be whole-number KES amounts.

## Production

Switch `Mpesa:Environment` to `Production` only after Safaricom has enabled B2C on the production shortcode and all sandbox callback/ledger checks pass. Use production credentials and the production security credential only in a secret store/environment configuration. Never reuse sandbox credentials or assume that a successful request acknowledgement means funds were delivered; only the result callback marks a loan disbursed.
