namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5254 = Foo of Foo5253 | Bar

[<RequireQualifiedAccess>]
module Foo5254 =
    let foo: Foo5254 = Foo5254.Foo Foo5253.foo
