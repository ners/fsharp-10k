namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6476 = Foo of Foo6475 | Bar

[<RequireQualifiedAccess>]
module Foo6476 =
    let foo: Foo6476 = Foo6476.Foo Foo6475.foo
