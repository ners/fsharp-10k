namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3176 = Foo of Foo3175 | Bar

[<RequireQualifiedAccess>]
module Foo3176 =
    let foo: Foo3176 = Foo3176.Foo Foo3175.foo
