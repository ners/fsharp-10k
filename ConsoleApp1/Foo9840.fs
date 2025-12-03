namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9840 = Foo of Foo9839 | Bar

[<RequireQualifiedAccess>]
module Foo9840 =
    let foo: Foo9840 = Foo9840.Foo Foo9839.foo
