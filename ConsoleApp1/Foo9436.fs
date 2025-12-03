namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9436 = Foo of Foo9435 | Bar

[<RequireQualifiedAccess>]
module Foo9436 =
    let foo: Foo9436 = Foo9436.Foo Foo9435.foo
