namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2667 = Foo of Foo2666 | Bar

[<RequireQualifiedAccess>]
module Foo2667 =
    let foo: Foo2667 = Foo2667.Foo Foo2666.foo
