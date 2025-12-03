namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5066 = Foo of Foo5065 | Bar

[<RequireQualifiedAccess>]
module Foo5066 =
    let foo: Foo5066 = Foo5066.Foo Foo5065.foo
