namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9856 = Foo of Foo9855 | Bar

[<RequireQualifiedAccess>]
module Foo9856 =
    let foo: Foo9856 = Foo9856.Foo Foo9855.foo
