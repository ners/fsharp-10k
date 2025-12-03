namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5452 = Foo of Foo5451 | Bar

[<RequireQualifiedAccess>]
module Foo5452 =
    let foo: Foo5452 = Foo5452.Foo Foo5451.foo
