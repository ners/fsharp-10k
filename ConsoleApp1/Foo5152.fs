namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5152 = Foo of Foo5151 | Bar

[<RequireQualifiedAccess>]
module Foo5152 =
    let foo: Foo5152 = Foo5152.Foo Foo5151.foo
