namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5097 = Foo of Foo5096 | Bar

[<RequireQualifiedAccess>]
module Foo5097 =
    let foo: Foo5097 = Foo5097.Foo Foo5096.foo
