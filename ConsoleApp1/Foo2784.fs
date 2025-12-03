namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2784 = Foo of Foo2783 | Bar

[<RequireQualifiedAccess>]
module Foo2784 =
    let foo: Foo2784 = Foo2784.Foo Foo2783.foo
