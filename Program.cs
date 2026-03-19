namespace ReverseDigits;

internal class Program
{
    static void Main(string[] args)
    {
        while (true)
        {
            long.TryParse(Console.ReadLine(), out long inInt);
            Console.WriteLine(reverseInteger(inInt));
        }
    }


    static long reverseInteger(long inInteger)
    {
        long reversed = 0;
        long remainder;

        while(inInteger != 0)
        {
            remainder = inInteger % 10L;
            inInteger /= 10L;
            reversed = reversed*10 + remainder;
        }

        return reversed;
    }

}
/*
Problem:
- Given a 64-bit integer, reverse its digits.

Assumption:
- Negative numbers are also valid.
- Must handle the case where the reversed integer is overflow.

Example:
- Input: 123
  Output: 321
- Input: -123
  Output: -321
- Input: 8085774586302733229 Output: 0
  Explanation: The reversed integer 9223372036854775808 overflows by 1 so we return 0.

Approach:
- Use modulo by 10 to get a digit at ones' place of the input and
  dividing by 10 to shift it to the right (eliminate the ones' place).

Solution:
- Initialize the output as a 64-bit integer.
- If the input is not zero yet, keep multiply the output and diving the
  input by 10 so that: output = (output * 10) + (input % 10) and
  input = input / 10.
- Also, remember to check the overflow/underflow of the output and return
  0 if necessary.

Cost:
- O(m) time, O(1) space, where m is log10 of the input.
*/

//package leetcode

//import(
//	"math"
//	"testing"

//	"github.com/hoanhan101/algo/common"
//)

//func TestReverseInteger(t* testing.T)
//    {
//    tests:= []struct {
//		in       int64
//        expected int64
//}{
//		{0, 0},
//		{ 1, 1},
//		{ 10, 1},
//		{ 12, 21},
//		{ 123, 321},
//		{ -123, -321},
//		{ 8085774586302733229, 0},
//		{ 7085774586302733229, 9223372036854775807},
//		{ 1085774586302733229, 9223372036854775801},
//		{ -8085774586302733229, -9223372036854775808},
//		{ -9085774586302733229, 0},
//	}

//	for _, tt := range tests {
//result:= reverseInteger(tt.in)

//        common.Equal(t, tt.expected, result)

//    }
//}
