namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3133 = Foo of Foo3132 | Bar

[<RequireQualifiedAccess>]
module Foo3133 =
    let foo: Foo3133 = Foo3133.Foo Foo3132.foo
