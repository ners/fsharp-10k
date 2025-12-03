namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo389 = Foo of Foo388 | Bar

[<RequireQualifiedAccess>]
module Foo389 =
    let foo: Foo389 = Foo389.Foo Foo388.foo
