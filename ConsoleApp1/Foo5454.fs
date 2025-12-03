namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5454 = Foo of Foo5453 | Bar

[<RequireQualifiedAccess>]
module Foo5454 =
    let foo: Foo5454 = Foo5454.Foo Foo5453.foo
