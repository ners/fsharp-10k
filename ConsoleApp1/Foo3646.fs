namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3646 = Foo of Foo3645 | Bar

[<RequireQualifiedAccess>]
module Foo3646 =
    let foo: Foo3646 = Foo3646.Foo Foo3645.foo
