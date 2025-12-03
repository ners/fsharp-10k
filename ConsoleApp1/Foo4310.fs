namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4310 = Foo of Foo4309 | Bar

[<RequireQualifiedAccess>]
module Foo4310 =
    let foo: Foo4310 = Foo4310.Foo Foo4309.foo
