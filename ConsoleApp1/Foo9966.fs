namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9966 = Foo of Foo9965 | Bar

[<RequireQualifiedAccess>]
module Foo9966 =
    let foo: Foo9966 = Foo9966.Foo Foo9965.foo
