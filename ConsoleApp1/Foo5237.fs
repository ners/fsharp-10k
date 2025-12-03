namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5237 = Foo of Foo5236 | Bar

[<RequireQualifiedAccess>]
module Foo5237 =
    let foo: Foo5237 = Foo5237.Foo Foo5236.foo
