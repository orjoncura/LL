import type { Metadata } from "next";
import { Inter } from "next/font/google";
import {getEnv} from '@/utils/Models/EnvironmentVariables';
import ProtectedLayout from '../components/ProtectedLayout';

import "./globals.css";
import 'bootstrap/dist/css/bootstrap.min.css';

const inter = Inter({ subsets: ["latin"]});

export const metadata: Metadata = {
    title: getEnv().Application_Name || '',
  description: "Become your own teacher",
};

export default function RootLayout({
  children,
}: Readonly<{
  children: React.ReactNode;
}>) {
  return (
      <html lang="en" >
        <link rel="icon" href="/favicon.ico" sizes="any" />
        <link rel="icon" href="/Images/logo-192.png" type="image/png" sizes="192x192" />
        <link rel="manifest" href="/manifest.json" />
        <body className="mainTxt">
          <ProtectedLayout children={children} />
        </body>
      </html>
  );
}
