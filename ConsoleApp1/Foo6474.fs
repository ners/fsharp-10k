namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6474 = Foo of Foo6473 | Bar

[<RequireQualifiedAccess>]
module Foo6474 =
    let foo: Foo6474 = Foo6474.Foo Foo6473.foo
