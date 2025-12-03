namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5944 = Foo of Foo5943 | Bar

[<RequireQualifiedAccess>]
module Foo5944 =
    let foo: Foo5944 = Foo5944.Foo Foo5943.foo
