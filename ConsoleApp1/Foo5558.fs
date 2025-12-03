namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5558 = Foo of Foo5557 | Bar

[<RequireQualifiedAccess>]
module Foo5558 =
    let foo: Foo5558 = Foo5558.Foo Foo5557.foo
