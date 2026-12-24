# Water Pricing Slabs

## About this document

This document explains the idea of water pricing slabs in the Smart Water Billing System, which is a training project. It does not list slab limits or prices, because they are sample data that billing staff can change; the current values are kept in the system.

## What a pricing slab is

A pricing slab is a range of monthly water consumption that has its own price. Each pricing slab stores a slab number, a description, the upper limit of consumption for the slab, the price per cubic meter of water, the price of the sewage service, a note and the property type it belongs to.

## How progressive slab pricing works

Water is not priced at a single rate. The monthly consumption is split across the pricing slabs in order. The first portion of the consumption is charged at the price of the first slab, up to the limit of that slab. The next portion is charged at the price of the second slab, and so on, slab by slab. Each portion is charged only at the price of the slab it falls into.

## Pricing slabs depend on the property type

Pricing slabs are defined separately for each property type, so two property types can have different limits and prices. When an invoice is created, the system uses the pricing slabs of the property type of the subscription.

## Property types without pricing slabs

An invoice can only be created for a subscription whose property type has pricing slabs. If the property type of a subscription has no pricing slabs, the system cannot create an invoice for that subscription and returns an error saying that the slab distribution was not found. In the sample data, some property types have no pricing slabs.

## Viewing and updating pricing slabs

Billing staff can list all pricing slabs, ordered by property type and then by slab number, and can update the data of a slab, such as its limit and its prices. Because pricing slabs can be updated, the current prices must be read from the system and not from this document.