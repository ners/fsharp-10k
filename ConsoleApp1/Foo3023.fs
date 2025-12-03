namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3023 = Foo of Foo3022 | Bar

[<RequireQualifiedAccess>]
module Foo3023 =
    let foo: Foo3023 = Foo3023.Foo Foo3022.foo
