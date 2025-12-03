namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4096 = Foo of Foo4095 | Bar

[<RequireQualifiedAccess>]
module Foo4096 =
    let foo: Foo4096 = Foo4096.Foo Foo4095.foo
