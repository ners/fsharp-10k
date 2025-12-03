namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2261 = Foo of Foo2260 | Bar

[<RequireQualifiedAccess>]
module Foo2261 =
    let foo: Foo2261 = Foo2261.Foo Foo2260.foo
