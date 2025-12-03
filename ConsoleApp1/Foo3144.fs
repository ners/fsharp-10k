namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3144 = Foo of Foo3143 | Bar

[<RequireQualifiedAccess>]
module Foo3144 =
    let foo: Foo3144 = Foo3144.Foo Foo3143.foo
