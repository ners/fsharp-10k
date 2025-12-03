namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9548 = Foo of Foo9547 | Bar

[<RequireQualifiedAccess>]
module Foo9548 =
    let foo: Foo9548 = Foo9548.Foo Foo9547.foo
