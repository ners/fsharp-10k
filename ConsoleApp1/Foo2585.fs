namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2585 = Foo of Foo2584 | Bar

[<RequireQualifiedAccess>]
module Foo2585 =
    let foo: Foo2585 = Foo2585.Foo Foo2584.foo
