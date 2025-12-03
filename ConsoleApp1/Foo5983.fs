namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5983 = Foo of Foo5982 | Bar

[<RequireQualifiedAccess>]
module Foo5983 =
    let foo: Foo5983 = Foo5983.Foo Foo5982.foo
