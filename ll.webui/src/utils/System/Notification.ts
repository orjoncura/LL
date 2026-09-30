export async function SendLocalNotifications(title: string, body: string, onlyIfGranted = false): Promise<string> {

    if (!('Notification' in window)) 
      return 'Notifications are not supported.';

    if (onlyIfGranted) {
      if (Notification.permission !== 'granted')
        return 'Notification permission is not granted.';

      new Notification(title, {
        body: body,
        icon: '/favicon.ico',
      });

      return 'Local notification displayed!';
    }

    const notificationPermission = Notification.permission;
    
    if (notificationPermission === 'denied') 
      return 'Notification permission denied. Please enable it in browser settings.';
    

    if (notificationPermission === 'default') {
      const permission = await Notification.requestPermission();

      if (permission !== 'granted') 
        return 'Permission not granted for local notifications.';
      
    }

    // Create and display the local notification
    new Notification(title, {
      body: body,
      icon: '/favicon.ico', 
    });

    return 'Local notification displayed!';
}
