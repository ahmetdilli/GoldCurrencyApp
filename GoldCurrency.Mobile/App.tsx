
import React, { useState } from "react";

import {
  View,
  Text,
  ScrollView,
  TouchableOpacity,
  StyleSheet,
  ActivityIndicator,
  Linking,
  RefreshControl
} from "react-native";

import {
  QueryClient,
  QueryClientProvider
} from "@tanstack/react-query";

import { useMarket } from "./src/hooks/useMarket";
import PriceCard from "./src/components/PriceCard";

import {
  darkColors,
  lightColors
} from "./src/theme/colors";

const queryClient = new QueryClient();

function HomeScreen() {
  const [isDark, setIsDark] = useState(true);

  const colors = isDark ? darkColors : lightColors;

  const {
    data,
    isLoading,
    isError,
    refetch,
    isFetching
  } = useMarket();

  if (isLoading) {
    return (
      <View style={[styles.center, {
        backgroundColor: colors.background
      }]}>
        <ActivityIndicator size="large" color={colors.accent} />
        <Text style={{ color: colors.text, marginTop: 12 }}>
          Piyasa verileri yükleniyor...
        </Text>
      </View>
    );
  }

  if (isError || !data) {
    return (
      <View style={[styles.center, {
        backgroundColor: colors.background
      }]}>
        <Text style={{ color: colors.negative, fontSize: 16 }}>
          Veriler alınamadı.
        </Text>

        <TouchableOpacity
          onPress={() => refetch()}
          style={styles.retryButton}
        >
          <Text style={{ color: "#FFFFFF" }}>
            Tekrar Dene
          </Text>
        </TouchableOpacity>
      </View>
    );
  }

  const updatedAt = new Date(data.updatedAt);

  return (
    <ScrollView
      style={{ backgroundColor: colors.background }}
      contentContainerStyle={styles.container}
      refreshControl={
        <RefreshControl
          refreshing={isFetching}
          onRefresh={async () => { await refetch() }}
        />
      }

    >
      <View style={styles.header}>
        <View>
          <Text style={[styles.title, { color: colors.text }]}>
            GoldCurrency
          </Text>

          <Text style={{ color: colors.secondary }}>
            Altın ve Döviz Takip
          </Text>
        </View>

        <TouchableOpacity
          onPress={() => setIsDark(!isDark)}
          style={[styles.themeButton, {
            backgroundColor: colors.card
          }]}
        >
          <Text style={{ color: colors.text }}>
            {isDark ? "☀️ Açık" : "🌙 Koyu"}
          </Text>
        </TouchableOpacity>
      </View>

      <View style={[styles.status, {
        backgroundColor: colors.card
      }]}>
        <Text style={{ color: colors.secondary }}>
          Piyasa durumu: {data.marketStatus}
        </Text>

        <Text style={{ color: colors.secondary, fontSize: 12 }}>
          Güncelleme: {updatedAt.toLocaleString("tr-TR")}
        </Text>
      </View>

      <Text style={[styles.sectionTitle, {
        color: colors.text
      }]}>
        🪙 Altın Fiyatları
      </Text>

      {data.gold.map(item => (
        <PriceCard
          key={item.code}
          item={item}
          colors={colors}
        />
      ))}

      <Text style={[styles.sectionTitle, {
        color: colors.text
      }]}>
        💱 Döviz Kurları
      </Text>

      {data.currencies.map(item => (
        <PriceCard
          key={item.code}
          item={item}
          colors={colors}
        />
      ))}

      <TouchableOpacity
        onPress={() => Linking.openURL(data.sourceUrl)}
        style={styles.source}
      >
        <Text style={{ color: colors.accent }}>
          Kaynak: {data.sourceName} ↗
        </Text>
      </TouchableOpacity>

      <Text style={{
        color: colors.secondary,
        textAlign: "center",
        marginTop: 10,
        fontSize: 11
      }}>
        Veriler bilgilendirme amaçlıdır.
        Yatırım tavsiyesi değildir.
      </Text>
    </ScrollView>
  );
}

export default function App() {
  return (
    <QueryClientProvider client={queryClient}>
      <HomeScreen />
    </QueryClientProvider>
  );
}

const styles = StyleSheet.create({
  container: {
    padding: 18,
    paddingTop: 55,
    paddingBottom: 40
  },
  center: {
    flex: 1,
    justifyContent: "center",
    alignItems: "center"
  },
  header: {
    flexDirection: "row",
    justifyContent: "space-between",
    alignItems: "center",
    marginBottom: 22
  },
  title: {
    fontSize: 25,
    fontWeight: "800"
  },
  themeButton: {
    padding: 12,
    borderRadius: 12
  },
  status: {
    padding: 14,
    borderRadius: 12,
    marginBottom: 24,
    gap: 7
  },
  sectionTitle: {
    fontSize: 19,
    fontWeight: "800",
    marginBottom: 14,
    marginTop: 5
  },
  source: {
    alignItems: "center",
    marginTop: 20,
    padding: 12
  },
  retryButton: {
    backgroundColor: "#2878E5",
    padding: 12,
    borderRadius: 8,
    marginTop: 15
  }
});
