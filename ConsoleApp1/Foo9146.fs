namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9146 = Foo of Foo9145 | Bar

[<RequireQualifiedAccess>]
module Foo9146 =
    let foo: Foo9146 = Foo9146.Foo Foo9145.foo
