namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5709 = Foo of Foo5708 | Bar

[<RequireQualifiedAccess>]
module Foo5709 =
    let foo: Foo5709 = Foo5709.Foo Foo5708.foo
