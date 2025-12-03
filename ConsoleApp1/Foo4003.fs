namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4003 = Foo of Foo4002 | Bar

[<RequireQualifiedAccess>]
module Foo4003 =
    let foo: Foo4003 = Foo4003.Foo Foo4002.foo
