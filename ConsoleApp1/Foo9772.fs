namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9772 = Foo of Foo9771 | Bar

[<RequireQualifiedAccess>]
module Foo9772 =
    let foo: Foo9772 = Foo9772.Foo Foo9771.foo
