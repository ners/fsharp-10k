namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2480 = Foo of Foo2479 | Bar

[<RequireQualifiedAccess>]
module Foo2480 =
    let foo: Foo2480 = Foo2480.Foo Foo2479.foo
