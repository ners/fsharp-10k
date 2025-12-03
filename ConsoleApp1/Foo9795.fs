namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9795 = Foo of Foo9794 | Bar

[<RequireQualifiedAccess>]
module Foo9795 =
    let foo: Foo9795 = Foo9795.Foo Foo9794.foo
