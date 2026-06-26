window.mazaRoutes = {
    getCurrentPosition: () => new Promise((resolve, reject) => {
        if (!navigator.geolocation) {
            reject(new Error("Geolocation is not supported by this browser."));
            return;
        }

        navigator.geolocation.getCurrentPosition(
            position => resolve({
                latitude: position.coords.latitude,
                longitude: position.coords.longitude
            }),
            error => reject(new Error(error?.message || "Location permission denied.")),
            {
                enableHighAccuracy: true,
                timeout: 7000,
                maximumAge: 30000
            });
    })
};
