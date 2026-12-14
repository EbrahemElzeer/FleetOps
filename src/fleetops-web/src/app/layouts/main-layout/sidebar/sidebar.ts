import { Component } from '@angular/core';
import { LucideDynamicIcon } from '@lucide/angular';
import { RouterLink, RouterLinkActive } from '@angular/router';
@Component({
  selector: 'app-sidebar',
  imports: [LucideDynamicIcon, RouterLink, RouterLinkActive],
  styleUrl: './sidebar.scss',
  templateUrl: './sidebar.html',
})
export class Sidebar {
  protected readonly menuItems = [
    { id: 'overview', label: 'Overview', icon: 'house', route: '/overview' },
    { id: 'orders', label: 'Orders', icon: 'package', route: '/orders' },
    { id: 'drivers', label: 'Drivers', icon: 'users', route: null },
    { id: 'tracking', label: 'Live Tracking', icon: 'map-pin', route: null },
    { id: 'analytics', label: 'Analytics', icon: 'chart-column', route: null },
  ];
  protected readonly operationItems = [
    { id: 'fleet', label: 'Fleet', icon: 'truck' },
    { id: 'notifications', label: 'Notifications', icon: 'bell' },
    { id: 'settings', label: 'Settings', icon: 'settings' },
  ];
}
