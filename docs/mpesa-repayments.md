# M-Pesa borrower repayments

Borrowers can request an STK Push from an active or overdue loan statement. The configured Daraja environment defaults to Sandbox. A repayment and its schedule allocations are created only after a callback is matched to the saved CheckoutRequestID and its amount, receipt number, and phone number are validated. Failed and timed-out prompts are retained as repayment attempts without creating a repayment. Repeated callbacks are idempotent.

The callback endpoint is `POST /mpesa/callback`, permits anonymous provider requests, and is excluded from antiforgery validation. It verifies callback shape and correlates the checkout and merchant request IDs against a pending attempt. The application cannot prove that a callback came from Safaricom cryptographically; the callback URL should be public HTTPS, and only persisted, high-entropy Daraja checkout IDs with matching transaction data are accepted.

## Sandbox credentials

Never put actual values in source control or send them in chat. From the repository root, run these commands in your own terminal and replace each placeholder locally:

```powershell
dotnet user-secrets set "Mpesa:ConsumerKey" "<your-consumer-key>" --project Kredvanta\Kredvanta.csproj
dotnet user-secrets set "Mpesa:ConsumerSecret" "<your-consumer-secret>" --project Kredvanta\Kredvanta.csproj
dotnet user-secrets set "Mpesa:Shortcode" "<your-sandbox-shortcode>" --project Kredvanta\Kredvanta.csproj
dotnet user-secrets set "Mpesa:Passkey" "<your-sandbox-passkey>" --project Kredvanta\Kredvanta.csproj
dotnet user-secrets set "Mpesa:CallbackBaseUrl" "https://<public-https-host>" --project Kredvanta\Kredvanta.csproj
dotnet user-secrets set "Mpesa:Environment" "Sandbox" --project Kredvanta\Kredvanta.csproj
```

`Environment` is not a credential and defaults to `Sandbox`; the final command explicitly sets it for clarity. `CallbackBaseUrl` is the public site base URL, not a path; the application appends `/mpesa/callback`. Daraja must be able to reach that endpoint over HTTPS. Configure the sandbox app's STK Push product, shortcode, consumer key/secret, and passkey together.

The equivalent MonsterASP.NET environment variables for a later deployment are:

- `Mpesa__ConsumerKey`
- `Mpesa__ConsumerSecret`
- `Mpesa__Shortcode`
- `Mpesa__Passkey`
- `Mpesa__CallbackBaseUrl`
- `Mpesa__Environment` (set to `Production` only after production Daraja configuration and callback verification)

Do not use production values in local Sandbox testing. No credentials are required to build the application; without STK configuration, borrower initiation reports that online M-Pesa repayments are unavailable.

## Database migration

Migration `AddMpesaRepaymentAttempts` creates the inbound attempt table needed to persist CheckoutRequestIDs and failed requests. It is separate from `AddMpesaDisbursementTracking`, which adds fields to `LoanDisbursements` for outbound payouts. Generate an idempotent script with:

```powershell
dotnet ef migrations script --idempotent --project Kredvanta\Kredvanta.csproj --startup-project Kredvanta\Kredvanta.csproj
```

Review and apply the generated script to the intended database only after checking its migration history and backup.
