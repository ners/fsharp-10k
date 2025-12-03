namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3210 = Foo of Foo3209 | Bar

[<RequireQualifiedAccess>]
module Foo3210 =
    let foo: Foo3210 = Foo3210.Foo Foo3209.foo
