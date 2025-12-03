namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3145 = Foo of Foo3144 | Bar

[<RequireQualifiedAccess>]
module Foo3145 =
    let foo: Foo3145 = Foo3145.Foo Foo3144.foo
