namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5567 = Foo of Foo5566 | Bar

[<RequireQualifiedAccess>]
module Foo5567 =
    let foo: Foo5567 = Foo5567.Foo Foo5566.foo
