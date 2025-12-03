namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo366 = Foo of Foo365 | Bar

[<RequireQualifiedAccess>]
module Foo366 =
    let foo: Foo366 = Foo366.Foo Foo365.foo
