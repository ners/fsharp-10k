namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo921 = Foo of Foo920 | Bar

[<RequireQualifiedAccess>]
module Foo921 =
    let foo: Foo921 = Foo921.Foo Foo920.foo
