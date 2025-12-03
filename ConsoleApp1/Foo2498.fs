namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2498 = Foo of Foo2497 | Bar

[<RequireQualifiedAccess>]
module Foo2498 =
    let foo: Foo2498 = Foo2498.Foo Foo2497.foo
