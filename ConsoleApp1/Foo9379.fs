namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9379 = Foo of Foo9378 | Bar

[<RequireQualifiedAccess>]
module Foo9379 =
    let foo: Foo9379 = Foo9379.Foo Foo9378.foo
