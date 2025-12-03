namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo125 = Foo of Foo124 | Bar

[<RequireQualifiedAccess>]
module Foo125 =
    let foo: Foo125 = Foo125.Foo Foo124.foo
