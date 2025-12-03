namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6582 = Foo of Foo6581 | Bar

[<RequireQualifiedAccess>]
module Foo6582 =
    let foo: Foo6582 = Foo6582.Foo Foo6581.foo
