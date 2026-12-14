import { ApplicationConfig, provideBrowserGlobalErrorListeners } from '@angular/core';
import { provideRouter } from '@angular/router';
import { routes } from './app.routes';
import {
  provideLucideIcons,
  LucideHouse,
  LucidePackage,
  LucideUsers,
  LucideMapPin,
  LucideChartColumn,
  LucideTruck,
  LucideBell,
  LucideSettings,
} from '@lucide/angular';
export const appConfig: ApplicationConfig = {
  providers: [
    provideBrowserGlobalErrorListeners(),
    provideRouter(routes),
    provideLucideIcons(
      LucideHouse,
      LucidePackage,
      LucideUsers,
      LucideMapPin,
      LucideChartColumn,
      LucideTruck,
      LucideBell,
      LucideSettings,
    ),
  ],
};
