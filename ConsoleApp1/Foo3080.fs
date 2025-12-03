namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3080 = Foo of Foo3079 | Bar

[<RequireQualifiedAccess>]
module Foo3080 =
    let foo: Foo3080 = Foo3080.Foo Foo3079.foo
