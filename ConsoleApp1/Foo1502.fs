namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1502 = Foo of Foo1501 | Bar

[<RequireQualifiedAccess>]
module Foo1502 =
    let foo: Foo1502 = Foo1502.Foo Foo1501.foo
