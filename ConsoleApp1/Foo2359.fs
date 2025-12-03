namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2359 = Foo of Foo2358 | Bar

[<RequireQualifiedAccess>]
module Foo2359 =
    let foo: Foo2359 = Foo2359.Foo Foo2358.foo
