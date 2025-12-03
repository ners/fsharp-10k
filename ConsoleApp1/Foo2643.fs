namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2643 = Foo of Foo2642 | Bar

[<RequireQualifiedAccess>]
module Foo2643 =
    let foo: Foo2643 = Foo2643.Foo Foo2642.foo
