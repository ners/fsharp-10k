namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3690 = Foo of Foo3689 | Bar

[<RequireQualifiedAccess>]
module Foo3690 =
    let foo: Foo3690 = Foo3690.Foo Foo3689.foo
