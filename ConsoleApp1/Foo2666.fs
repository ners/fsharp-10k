namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2666 = Foo of Foo2665 | Bar

[<RequireQualifiedAccess>]
module Foo2666 =
    let foo: Foo2666 = Foo2666.Foo Foo2665.foo
