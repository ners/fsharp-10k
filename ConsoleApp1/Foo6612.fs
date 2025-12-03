namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6612 = Foo of Foo6611 | Bar

[<RequireQualifiedAccess>]
module Foo6612 =
    let foo: Foo6612 = Foo6612.Foo Foo6611.foo
