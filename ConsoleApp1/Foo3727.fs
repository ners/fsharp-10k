namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3727 = Foo of Foo3726 | Bar

[<RequireQualifiedAccess>]
module Foo3727 =
    let foo: Foo3727 = Foo3727.Foo Foo3726.foo
