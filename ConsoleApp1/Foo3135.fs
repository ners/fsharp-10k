namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3135 = Foo of Foo3134 | Bar

[<RequireQualifiedAccess>]
module Foo3135 =
    let foo: Foo3135 = Foo3135.Foo Foo3134.foo
