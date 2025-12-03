namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4113 = Foo of Foo4112 | Bar

[<RequireQualifiedAccess>]
module Foo4113 =
    let foo: Foo4113 = Foo4113.Foo Foo4112.foo
