namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5314 = Foo of Foo5313 | Bar

[<RequireQualifiedAccess>]
module Foo5314 =
    let foo: Foo5314 = Foo5314.Foo Foo5313.foo
