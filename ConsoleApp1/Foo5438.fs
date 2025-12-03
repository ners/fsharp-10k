namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5438 = Foo of Foo5437 | Bar

[<RequireQualifiedAccess>]
module Foo5438 =
    let foo: Foo5438 = Foo5438.Foo Foo5437.foo
