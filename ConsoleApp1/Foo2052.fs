namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2052 = Foo of Foo2051 | Bar

[<RequireQualifiedAccess>]
module Foo2052 =
    let foo: Foo2052 = Foo2052.Foo Foo2051.foo
