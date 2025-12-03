namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo675 = Foo of Foo674 | Bar

[<RequireQualifiedAccess>]
module Foo675 =
    let foo: Foo675 = Foo675.Foo Foo674.foo
