namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5581 = Foo of Foo5580 | Bar

[<RequireQualifiedAccess>]
module Foo5581 =
    let foo: Foo5581 = Foo5581.Foo Foo5580.foo
