namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6357 = Foo of Foo6356 | Bar

[<RequireQualifiedAccess>]
module Foo6357 =
    let foo: Foo6357 = Foo6357.Foo Foo6356.foo
