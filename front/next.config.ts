import type { NextConfig } from "next";

const nextConfig: NextConfig = {
  /* config options here */
  // Permite que el servidor de desarrollo acepte peticiones desde los orígenes usados para compartir la demo.
  allowedDevOrigins: ["*.ngrok-free.app", "192.168.100.86", "192.168.100.*"],
  cacheComponents: true,
  partialPrefetching: true,
  // Por defecto las Server Actions aceptan 1 MB. El registro de medidas envía dos archivos de hasta 15 MB cada uno.
  experimental: {
    agentUpgrade: "latest",
    serverActions: {
      bodySizeLimit: "32mb",
    },
  },
  turbopack: {
    rules: {
      "*.css": {
        loaders: ["@tailwindcss/turbopack"],
        as: "*.css",
      },
    },
  },
};

export default nextConfig;
