namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4302 = Foo of Foo4301 | Bar

[<RequireQualifiedAccess>]
module Foo4302 =
    let foo: Foo4302 = Foo4302.Foo Foo4301.foo
