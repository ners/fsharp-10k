namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6581 = Foo of Foo6580 | Bar

[<RequireQualifiedAccess>]
module Foo6581 =
    let foo: Foo6581 = Foo6581.Foo Foo6580.foo
