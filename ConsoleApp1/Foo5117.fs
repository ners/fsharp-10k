namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5117 = Foo of Foo5116 | Bar

[<RequireQualifiedAccess>]
module Foo5117 =
    let foo: Foo5117 = Foo5117.Foo Foo5116.foo
