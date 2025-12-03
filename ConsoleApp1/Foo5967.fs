namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5967 = Foo of Foo5966 | Bar

[<RequireQualifiedAccess>]
module Foo5967 =
    let foo: Foo5967 = Foo5967.Foo Foo5966.foo
