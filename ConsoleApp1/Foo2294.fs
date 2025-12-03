namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2294 = Foo of Foo2293 | Bar

[<RequireQualifiedAccess>]
module Foo2294 =
    let foo: Foo2294 = Foo2294.Foo Foo2293.foo
