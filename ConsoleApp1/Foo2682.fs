namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2682 = Foo of Foo2681 | Bar

[<RequireQualifiedAccess>]
module Foo2682 =
    let foo: Foo2682 = Foo2682.Foo Foo2681.foo
