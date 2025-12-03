namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2817 = Foo of Foo2816 | Bar

[<RequireQualifiedAccess>]
module Foo2817 =
    let foo: Foo2817 = Foo2817.Foo Foo2816.foo
