namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5182 = Foo of Foo5181 | Bar

[<RequireQualifiedAccess>]
module Foo5182 =
    let foo: Foo5182 = Foo5182.Foo Foo5181.foo
