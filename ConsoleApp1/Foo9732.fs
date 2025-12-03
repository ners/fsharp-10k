namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9732 = Foo of Foo9731 | Bar

[<RequireQualifiedAccess>]
module Foo9732 =
    let foo: Foo9732 = Foo9732.Foo Foo9731.foo
