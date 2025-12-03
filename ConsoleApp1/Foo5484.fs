namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5484 = Foo of Foo5483 | Bar

[<RequireQualifiedAccess>]
module Foo5484 =
    let foo: Foo5484 = Foo5484.Foo Foo5483.foo
