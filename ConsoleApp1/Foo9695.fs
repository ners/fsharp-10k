namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9695 = Foo of Foo9694 | Bar

[<RequireQualifiedAccess>]
module Foo9695 =
    let foo: Foo9695 = Foo9695.Foo Foo9694.foo
