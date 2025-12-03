namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2051 = Foo of Foo2050 | Bar

[<RequireQualifiedAccess>]
module Foo2051 =
    let foo: Foo2051 = Foo2051.Foo Foo2050.foo
