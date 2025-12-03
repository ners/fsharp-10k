namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo408 = Foo of Foo407 | Bar

[<RequireQualifiedAccess>]
module Foo408 =
    let foo: Foo408 = Foo408.Foo Foo407.foo
