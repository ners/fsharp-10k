namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2335 = Foo of Foo2334 | Bar

[<RequireQualifiedAccess>]
module Foo2335 =
    let foo: Foo2335 = Foo2335.Foo Foo2334.foo
