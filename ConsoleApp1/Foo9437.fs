namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9437 = Foo of Foo9436 | Bar

[<RequireQualifiedAccess>]
module Foo9437 =
    let foo: Foo9437 = Foo9437.Foo Foo9436.foo
