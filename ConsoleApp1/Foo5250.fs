namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5250 = Foo of Foo5249 | Bar

[<RequireQualifiedAccess>]
module Foo5250 =
    let foo: Foo5250 = Foo5250.Foo Foo5249.foo
