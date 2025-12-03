namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9725 = Foo of Foo9724 | Bar

[<RequireQualifiedAccess>]
module Foo9725 =
    let foo: Foo9725 = Foo9725.Foo Foo9724.foo
