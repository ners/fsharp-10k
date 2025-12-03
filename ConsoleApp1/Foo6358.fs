namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6358 = Foo of Foo6357 | Bar

[<RequireQualifiedAccess>]
module Foo6358 =
    let foo: Foo6358 = Foo6358.Foo Foo6357.foo
