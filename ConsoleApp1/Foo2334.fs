namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2334 = Foo of Foo2333 | Bar

[<RequireQualifiedAccess>]
module Foo2334 =
    let foo: Foo2334 = Foo2334.Foo Foo2333.foo
