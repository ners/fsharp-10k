namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5203 = Foo of Foo5202 | Bar

[<RequireQualifiedAccess>]
module Foo5203 =
    let foo: Foo5203 = Foo5203.Foo Foo5202.foo
