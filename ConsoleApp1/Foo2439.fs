namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2439 = Foo of Foo2438 | Bar

[<RequireQualifiedAccess>]
module Foo2439 =
    let foo: Foo2439 = Foo2439.Foo Foo2438.foo
