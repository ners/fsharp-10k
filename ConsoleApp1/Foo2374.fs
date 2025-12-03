namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2374 = Foo of Foo2373 | Bar

[<RequireQualifiedAccess>]
module Foo2374 =
    let foo: Foo2374 = Foo2374.Foo Foo2373.foo
