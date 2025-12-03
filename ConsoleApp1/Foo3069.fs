namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3069 = Foo of Foo3068 | Bar

[<RequireQualifiedAccess>]
module Foo3069 =
    let foo: Foo3069 = Foo3069.Foo Foo3068.foo
