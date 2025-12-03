namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9533 = Foo of Foo9532 | Bar

[<RequireQualifiedAccess>]
module Foo9533 =
    let foo: Foo9533 = Foo9533.Foo Foo9532.foo
