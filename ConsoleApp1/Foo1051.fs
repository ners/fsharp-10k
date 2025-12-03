namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1051 = Foo of Foo1050 | Bar

[<RequireQualifiedAccess>]
module Foo1051 =
    let foo: Foo1051 = Foo1051.Foo Foo1050.foo
