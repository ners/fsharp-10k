namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2532 = Foo of Foo2531 | Bar

[<RequireQualifiedAccess>]
module Foo2532 =
    let foo: Foo2532 = Foo2532.Foo Foo2531.foo
