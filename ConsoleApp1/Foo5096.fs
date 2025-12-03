namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5096 = Foo of Foo5095 | Bar

[<RequireQualifiedAccess>]
module Foo5096 =
    let foo: Foo5096 = Foo5096.Foo Foo5095.foo
