namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9733 = Foo of Foo9732 | Bar

[<RequireQualifiedAccess>]
module Foo9733 =
    let foo: Foo9733 = Foo9733.Foo Foo9732.foo
