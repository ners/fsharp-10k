namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6360 = Foo of Foo6359 | Bar

[<RequireQualifiedAccess>]
module Foo6360 =
    let foo: Foo6360 = Foo6360.Foo Foo6359.foo
