namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5453 = Foo of Foo5452 | Bar

[<RequireQualifiedAccess>]
module Foo5453 =
    let foo: Foo5453 = Foo5453.Foo Foo5452.foo
