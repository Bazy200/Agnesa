export interface ICartItem {
  id: number;
  bookId: number;
  bookName: string;
  image: string | null;
  price: number;
  quantity: number;
}
