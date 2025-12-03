namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2350 = Foo of Foo2349 | Bar

[<RequireQualifiedAccess>]
module Foo2350 =
    let foo: Foo2350 = Foo2350.Foo Foo2349.foo
