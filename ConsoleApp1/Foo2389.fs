namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2389 = Foo of Foo2388 | Bar

[<RequireQualifiedAccess>]
module Foo2389 =
    let foo: Foo2389 = Foo2389.Foo Foo2388.foo
