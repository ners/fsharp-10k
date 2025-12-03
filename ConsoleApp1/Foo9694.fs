namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9694 = Foo of Foo9693 | Bar

[<RequireQualifiedAccess>]
module Foo9694 =
    let foo: Foo9694 = Foo9694.Foo Foo9693.foo
