namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3168 = Foo of Foo3167 | Bar

[<RequireQualifiedAccess>]
module Foo3168 =
    let foo: Foo3168 = Foo3168.Foo Foo3167.foo
