namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5943 = Foo of Foo5942 | Bar

[<RequireQualifiedAccess>]
module Foo5943 =
    let foo: Foo5943 = Foo5943.Foo Foo5942.foo
