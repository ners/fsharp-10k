namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2533 = Foo of Foo2532 | Bar

[<RequireQualifiedAccess>]
module Foo2533 =
    let foo: Foo2533 = Foo2533.Foo Foo2532.foo
