namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5360 = Foo of Foo5359 | Bar

[<RequireQualifiedAccess>]
module Foo5360 =
    let foo: Foo5360 = Foo5360.Foo Foo5359.foo
