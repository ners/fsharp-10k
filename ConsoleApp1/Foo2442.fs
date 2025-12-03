namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2442 = Foo of Foo2441 | Bar

[<RequireQualifiedAccess>]
module Foo2442 =
    let foo: Foo2442 = Foo2442.Foo Foo2441.foo
