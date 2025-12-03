namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1686 = Foo of Foo1685 | Bar

[<RequireQualifiedAccess>]
module Foo1686 =
    let foo: Foo1686 = Foo1686.Foo Foo1685.foo
