namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5756 = Foo of Foo5755 | Bar

[<RequireQualifiedAccess>]
module Foo5756 =
    let foo: Foo5756 = Foo5756.Foo Foo5755.foo
