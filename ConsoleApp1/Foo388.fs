namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo388 = Foo of Foo387 | Bar

[<RequireQualifiedAccess>]
module Foo388 =
    let foo: Foo388 = Foo388.Foo Foo387.foo
