namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4920 = Foo of Foo4919 | Bar

[<RequireQualifiedAccess>]
module Foo4920 =
    let foo: Foo4920 = Foo4920.Foo Foo4919.foo
