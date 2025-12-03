namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo303 = Foo of Foo302 | Bar

[<RequireQualifiedAccess>]
module Foo303 =
    let foo: Foo303 = Foo303.Foo Foo302.foo
