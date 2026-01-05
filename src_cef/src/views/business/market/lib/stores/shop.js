import { writable } from 'svelte/store';

function createShopStore() {
  const { subscribe, set, update } = writable({
    show: false,
    cartData: {},
    type: '',
    shopData: {
      menus: [
        {
          name: 'Продукты',
          type: "products",
          svg: '<svg xmlns="http://www.w3.org/2000/svg" viewBox="0 0 24 24"><path d="M11 9H9V2H7v7H5V2H3v7c0 2.12 1.66 3.84 3.75 3.97V22h2.5v-9.03C11.34 12.84 13 11.12 13 9V2h-2v7zm5-3v8h2.5v8H21V2c-2.76 0-5 2.24-5 4z"/></svg>',
          items: [17, 4, 3, 249, 6, 7, 8, 9, 10, 702]
        },
        {
          name: 'Техника',
          type: "tech",
          svg: '<svg xmlns="http://www.w3.org/2000/svg" viewBox="0 0 24 24"><path d="M3 13h8V3H3v10zm0 8h8v-6H3v6zm10 0h8V11h-8v10zm0-18v6h8V3h-8z"/></svg>',
          items: [225, 229, 231, 194, 228, 233, 232, 191, 41, 243, 184, 182, 400]
        },
        {
          name: 'Другое',
          type: "other",
          svg: '<svg xmlns="http://www.w3.org/2000/svg" viewBox="0 0 24 24"><path d="M3 2l2.01 18.23C5.13 21.23 5.97 22 7 22h10c1.03 0 1.87-.77 1.99-1.77L21 2H3zm9 17c-1.66 0-3-1.34-3-3 0-2 3-5.4 3-5.4s3 3.4 3 5.4c0 1.66-1.34 3-3 3zm6.33-11H5.67l-.44-4h13.53l-.43 4z"/></svg>',
          items: [223, 2, 230, 0, -5, 224, 226]
        }
      ],
      products: []
    }
  });

  return {
    subscribe,
    setShow: (value) => update(state => ({ ...state, show: value })),
    setProducts: (products) => update(state => {
      const mappedProducts = products.map(p => ({
        id: p.Id,
        name: p.Name,
        price: parseInt((p.Price || "0").replace(/[^\d]+/g, '')),
        itemId: p.ItemId,
        quantity: 0
      }));

      return {
        ...state,
        shopData: {
          ...state.shopData,
          products: mappedProducts
        }
      };
    }),
    addProductToCart: (id) => update(state => {
      const product = state.shopData.products.find(p => p.id === id);
      if (!product) return state;

      const currentQuantity = state.cartData[id]?.quantity || 0;
      return {
        ...state,
        cartData: {
          ...state.cartData,
          [id]: {
            ...product,
            quantity: currentQuantity + 1
          }
        }
      };
    }),
    setCartProductQuantity: ({index, quantity}) => update(state => {
      if (quantity <= 0) {
        const { [index]: removed, ...newCartData } = state.cartData;
        return {
          ...state,
          cartData: newCartData
        };
      }

      if (state.cartData[index]) {
        return {
          ...state,
          cartData: {
            ...state.cartData,
            [index]: {
              ...state.cartData[index],
              quantity
            }
          }
        };
      }
      return state;
    }),
    deleteProductFromCart: (index) => update(state => {
      const { [index]: removed, ...newCartData } = state.cartData;
      return {
        ...state,
        cartData: newCartData
      };
    }),
    removeAllFromCart: () => update(state => ({
      ...state,
      cartData: {}
    }))
  };
}

export const shopStore = createShopStore();