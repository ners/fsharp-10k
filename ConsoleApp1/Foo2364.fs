namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2364 = Foo of Foo2363 | Bar

[<RequireQualifiedAccess>]
module Foo2364 =
    let foo: Foo2364 = Foo2364.Foo Foo2363.foo
