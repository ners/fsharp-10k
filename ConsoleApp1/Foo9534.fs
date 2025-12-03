namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9534 = Foo of Foo9533 | Bar

[<RequireQualifiedAccess>]
module Foo9534 =
    let foo: Foo9534 = Foo9534.Foo Foo9533.foo
