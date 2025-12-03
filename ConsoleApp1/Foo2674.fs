namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2674 = Foo of Foo2673 | Bar

[<RequireQualifiedAccess>]
module Foo2674 =
    let foo: Foo2674 = Foo2674.Foo Foo2673.foo
