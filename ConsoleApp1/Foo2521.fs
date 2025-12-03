namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2521 = Foo of Foo2520 | Bar

[<RequireQualifiedAccess>]
module Foo2521 =
    let foo: Foo2521 = Foo2521.Foo Foo2520.foo
