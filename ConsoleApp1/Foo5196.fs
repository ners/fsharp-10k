namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5196 = Foo of Foo5195 | Bar

[<RequireQualifiedAccess>]
module Foo5196 =
    let foo: Foo5196 = Foo5196.Foo Foo5195.foo
