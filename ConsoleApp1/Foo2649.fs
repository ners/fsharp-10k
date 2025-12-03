namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2649 = Foo of Foo2648 | Bar

[<RequireQualifiedAccess>]
module Foo2649 =
    let foo: Foo2649 = Foo2649.Foo Foo2648.foo
