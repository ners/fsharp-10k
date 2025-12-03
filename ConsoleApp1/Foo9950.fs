namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9950 = Foo of Foo9949 | Bar

[<RequireQualifiedAccess>]
module Foo9950 =
    let foo: Foo9950 = Foo9950.Foo Foo9949.foo
