namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo68 = Foo of Foo67 | Bar

[<RequireQualifiedAccess>]
module Foo68 =
    let foo: Foo68 = Foo68.Foo Foo67.foo
