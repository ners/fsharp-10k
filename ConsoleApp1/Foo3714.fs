namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3714 = Foo of Foo3713 | Bar

[<RequireQualifiedAccess>]
module Foo3714 =
    let foo: Foo3714 = Foo3714.Foo Foo3713.foo
