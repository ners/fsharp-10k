namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4004 = Foo of Foo4003 | Bar

[<RequireQualifiedAccess>]
module Foo4004 =
    let foo: Foo4004 = Foo4004.Foo Foo4003.foo
