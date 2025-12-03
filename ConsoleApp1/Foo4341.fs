namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4341 = Foo of Foo4340 | Bar

[<RequireQualifiedAccess>]
module Foo4341 =
    let foo: Foo4341 = Foo4341.Foo Foo4340.foo
