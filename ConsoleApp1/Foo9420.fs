namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9420 = Foo of Foo9419 | Bar

[<RequireQualifiedAccess>]
module Foo9420 =
    let foo: Foo9420 = Foo9420.Foo Foo9419.foo
