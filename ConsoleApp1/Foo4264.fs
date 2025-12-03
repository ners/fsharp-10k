namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4264 = Foo of Foo4263 | Bar

[<RequireQualifiedAccess>]
module Foo4264 =
    let foo: Foo4264 = Foo4264.Foo Foo4263.foo
