namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4304 = Foo of Foo4303 | Bar

[<RequireQualifiedAccess>]
module Foo4304 =
    let foo: Foo4304 = Foo4304.Foo Foo4303.foo
