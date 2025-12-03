namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3645 = Foo of Foo3644 | Bar

[<RequireQualifiedAccess>]
module Foo3645 =
    let foo: Foo3645 = Foo3645.Foo Foo3644.foo
