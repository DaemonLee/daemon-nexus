import { Environment } from '@abp/ng.core';

const baseUrl = '';

const oAuthConfig = {
  issuer: '//',
  redirectUri: baseUrl || window.location.origin,
  clientId: 'DaemonNexus_App',
  responseType: 'code',
  scope: 'offline_access DaemonNexus',
  requireHttps: true,
};

export const environment = {
  production: true,
  application: {
    baseUrl: baseUrl || window.location.origin,
    name: 'Daemon Nexus',
    logoUrl: 'assets/branding/daemon-nexus-icon.png',
  },
  oAuthConfig,
  apis: {
    default: {
      url: '',
      rootNamespace: 'DaemonNexus',
    },
    AbpAccountPublic: {
      url: oAuthConfig.issuer,
      rootNamespace: 'AbpAccountPublic',
    },
  },
  remoteEnv: {
    url: '/getEnvConfig',
    mergeStrategy: 'deepmerge'
  }
} as Environment;
