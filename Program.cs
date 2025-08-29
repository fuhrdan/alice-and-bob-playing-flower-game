//*****************************************************************************
//** 3021. Alice and Bob Playing Flower Game                        leetcode **
//*****************************************************************************

long long flowerGame(int n, int m) {
    if((n + m % 2)==0) return 0;
    long long fruit = (n +1) / 2;
    long long coffee = (m + 1) / 2;
    long long hashbrown = n / 2;
    long long juice = m / 2;
    return fruit * juice + hashbrown * coffee;
}