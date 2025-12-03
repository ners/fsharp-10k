namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9183 = Foo of Foo9182 | Bar

[<RequireQualifiedAccess>]
module Foo9183 =
    let foo: Foo9183 = Foo9183.Foo Foo9182.foo
