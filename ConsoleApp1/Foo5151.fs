namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5151 = Foo of Foo5150 | Bar

[<RequireQualifiedAccess>]
module Foo5151 =
    let foo: Foo5151 = Foo5151.Foo Foo5150.foo
