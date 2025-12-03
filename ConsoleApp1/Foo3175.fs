namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3175 = Foo of Foo3174 | Bar

[<RequireQualifiedAccess>]
module Foo3175 =
    let foo: Foo3175 = Foo3175.Foo Foo3174.foo
