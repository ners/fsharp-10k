namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2725 = Foo of Foo2724 | Bar

[<RequireQualifiedAccess>]
module Foo2725 =
    let foo: Foo2725 = Foo2725.Foo Foo2724.foo
