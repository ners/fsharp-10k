namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9547 = Foo of Foo9546 | Bar

[<RequireQualifiedAccess>]
module Foo9547 =
    let foo: Foo9547 = Foo9547.Foo Foo9546.foo
