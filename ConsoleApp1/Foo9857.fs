namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9857 = Foo of Foo9856 | Bar

[<RequireQualifiedAccess>]
module Foo9857 =
    let foo: Foo9857 = Foo9857.Foo Foo9856.foo
