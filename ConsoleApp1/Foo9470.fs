namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9470 = Foo of Foo9469 | Bar

[<RequireQualifiedAccess>]
module Foo9470 =
    let foo: Foo9470 = Foo9470.Foo Foo9469.foo
