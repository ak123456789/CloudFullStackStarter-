export const environment = {
  production: false,
  apiBaseUrl: 'http://localhost:5000/api',
  msal: {
    clientId: '<entra-app-client-id>',
    authority: 'https://login.microsoftonline.com/<tenant-id>',
    scopes: ['api://<api-app-id>/access_as_user'],
  },
};
