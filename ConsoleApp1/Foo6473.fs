namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6473 = Foo of Foo6472 | Bar

[<RequireQualifiedAccess>]
module Foo6473 =
    let foo: Foo6473 = Foo6473.Foo Foo6472.foo
