namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3259 = Foo of Foo3258 | Bar

[<RequireQualifiedAccess>]
module Foo3259 =
    let foo: Foo3259 = Foo3259.Foo Foo3258.foo
