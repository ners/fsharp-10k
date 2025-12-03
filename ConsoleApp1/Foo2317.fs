namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2317 = Foo of Foo2316 | Bar

[<RequireQualifiedAccess>]
module Foo2317 =
    let foo: Foo2317 = Foo2317.Foo Foo2316.foo
