namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3590 = Foo of Foo3589 | Bar

[<RequireQualifiedAccess>]
module Foo3590 =
    let foo: Foo3590 = Foo3590.Foo Foo3589.foo
