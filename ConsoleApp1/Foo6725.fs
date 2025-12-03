namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6725 = Foo of Foo6724 | Bar

[<RequireQualifiedAccess>]
module Foo6725 =
    let foo: Foo6725 = Foo6725.Foo Foo6724.foo
