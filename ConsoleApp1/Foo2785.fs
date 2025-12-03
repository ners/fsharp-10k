namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2785 = Foo of Foo2784 | Bar

[<RequireQualifiedAccess>]
module Foo2785 =
    let foo: Foo2785 = Foo2785.Foo Foo2784.foo
