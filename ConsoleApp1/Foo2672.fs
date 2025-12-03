namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2672 = Foo of Foo2671 | Bar

[<RequireQualifiedAccess>]
module Foo2672 =
    let foo: Foo2672 = Foo2672.Foo Foo2671.foo
