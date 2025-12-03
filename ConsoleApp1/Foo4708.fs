namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4708 = Foo of Foo4707 | Bar

[<RequireQualifiedAccess>]
module Foo4708 =
    let foo: Foo4708 = Foo4708.Foo Foo4707.foo
