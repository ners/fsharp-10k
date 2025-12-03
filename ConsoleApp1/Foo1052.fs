namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1052 = Foo of Foo1051 | Bar

[<RequireQualifiedAccess>]
module Foo1052 =
    let foo: Foo1052 = Foo1052.Foo Foo1051.foo
