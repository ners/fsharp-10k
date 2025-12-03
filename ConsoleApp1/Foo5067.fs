namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5067 = Foo of Foo5066 | Bar

[<RequireQualifiedAccess>]
module Foo5067 =
    let foo: Foo5067 = Foo5067.Foo Foo5066.foo
