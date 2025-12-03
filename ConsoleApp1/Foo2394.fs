namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2394 = Foo of Foo2393 | Bar

[<RequireQualifiedAccess>]
module Foo2394 =
    let foo: Foo2394 = Foo2394.Foo Foo2393.foo
