namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2597 = Foo of Foo2596 | Bar

[<RequireQualifiedAccess>]
module Foo2597 =
    let foo: Foo2597 = Foo2597.Foo Foo2596.foo
