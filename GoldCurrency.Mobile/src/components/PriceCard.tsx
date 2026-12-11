
import React from "react";
import { View, Text, StyleSheet } from "react-native";
import { PriceModel } from "../models/MarketModel";
import { AppColors } from "../theme/colors";

interface Props {
    item: PriceModel;
    colors: AppColors;
}

export default function PriceCard({ item, colors }: Props) {
    const change = item.change24h === null
        ? null
        : item.change24h * 100;

    const changeColor =
        change === null
            ? colors.secondary
            : change >= 0
                ? colors.positive
                : colors.negative;

    const formatPrice = (value: number) => {
        return new Intl.NumberFormat("tr-TR", {
            minimumFractionDigits: 2,
            maximumFractionDigits: 2
        }).format(value);

    };

    return (
        <View style={[
            styles.card,
            { backgroundColor: colors.card, borderColor: colors.border }
        ]}>
            <View style={styles.header}>
                <View>
                    <Text style={[styles.name, { color: colors.text }]}>
                        {item.name}
                    </Text>

                    <Text style={{ color: colors.secondary, fontSize: 12 }}>
                        {item.code}
                    </Text>
                </View>

                <Text style={[styles.change, { color: changeColor }]}>
                    {change === null
                        ? "Değişim: --"
                        : `${change >= 0 ? "+" : ""}${change.toFixed(2)}%`}
                </Text>
            </View>

            <View style={styles.prices}>
                <View>
                    <Text style={{ color: colors.secondary }}>
                        Alış
                    </Text>

                    <Text style={[styles.price, { color: colors.text }]}>
                        {formatPrice(item.buy)} ₺
                    </Text>
                </View>

                <View>
                    <Text style={{ color: colors.secondary }}>
                        Satış
                    </Text>

                    <Text style={[styles.price, { color: colors.text }]}>
                        {formatPrice(item.sell)} ₺
                    </Text>
                </View>
            </View>
        </View>
    );
}

const styles = StyleSheet.create({
    card: {
        padding: 16,
        borderRadius: 14,
        borderWidth: 1,
        marginBottom: 12
    },
    header: {
        flexDirection: "row",
        justifyContent: "space-between",
        alignItems: "center"
    },
    name: {
        fontSize: 16,
        fontWeight: "700"
    },
    change: {
        fontSize: 13,
        fontWeight: "700"
    },
    prices: {
        flexDirection: "row",
        justifyContent: "space-between",
        marginTop: 18
    },
    price: {
        fontSize: 17,
        fontWeight: "700",
        marginTop: 5
    }
});