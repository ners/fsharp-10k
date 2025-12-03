namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3718 = Foo of Foo3717 | Bar

[<RequireQualifiedAccess>]
module Foo3718 =
    let foo: Foo3718 = Foo3718.Foo Foo3717.foo
