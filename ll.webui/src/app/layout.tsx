import type { Metadata } from "next";
import { Inter } from "next/font/google";
import { NextIntlClientProvider } from "next-intl";
import { getLocale, getMessages } from "next-intl/server";
import {getEnv} from '@/utils/Models/EnvironmentVariables';
import ProtectedLayout from '../components/ProtectedLayout';

import "./globals.css";
import 'bootstrap/dist/css/bootstrap.min.css';

const inter = Inter({ subsets: ["latin"]});

export const metadata: Metadata = {
    title: getEnv().Application_Name || '',
  description: "Become your own teacher",
};

export default async function RootLayout({
  children,
}: Readonly<{
  children: React.ReactNode;
}>) {
  const locale = await getLocale();
  const messages = await getMessages();

  return (
      <html lang={locale} >
        <link rel="icon" href="/favicon.ico" sizes="any" />
        <link rel="icon" href="/Images/logo-192.png" type="image/png" sizes="192x192" />
        <link rel="manifest" href="/manifest.json" />
        <body className="mainTxt">
          <NextIntlClientProvider locale={locale} messages={messages}>
            <ProtectedLayout children={children} />
          </NextIntlClientProvider>
        </body>
      </html>
    );
}
