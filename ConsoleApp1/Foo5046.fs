namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5046 = Foo of Foo5045 | Bar

[<RequireQualifiedAccess>]
module Foo5046 =
    let foo: Foo5046 = Foo5046.Foo Foo5045.foo
