namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo365 = Foo of Foo364 | Bar

[<RequireQualifiedAccess>]
module Foo365 =
    let foo: Foo365 = Foo365.Foo Foo364.foo
