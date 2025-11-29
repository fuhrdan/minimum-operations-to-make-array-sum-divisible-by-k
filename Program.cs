//*****************************************************************************
//** 3512. Minimum Operations to Make Array Sum Divisible by K      leetcode **
//*****************************************************************************
//** The sum of all numbers stands stubborn and tall,                        **
//** But k demands balance, a clean, even fall.                              **
//** Subtract what you must till the modulus is right                        **
//** And the fewest small steps bring the sum into light.                    **
//*****************************************************************************

int minOperations(int* nums, int numsSize, int k) {
    int retnum = 0;
    for(int i = 0; i < numsSize; i++)
    {
        retnum = retnum + nums[i];
    }
    while (retnum >= k) retnum = retnum - k;
    return retnum;
}