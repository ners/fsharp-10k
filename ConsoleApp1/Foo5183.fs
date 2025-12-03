namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5183 = Foo of Foo5182 | Bar

[<RequireQualifiedAccess>]
module Foo5183 =
    let foo: Foo5183 = Foo5183.Foo Foo5182.foo
