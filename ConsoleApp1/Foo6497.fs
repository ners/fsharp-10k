namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6497 = Foo of Foo6496 | Bar

[<RequireQualifiedAccess>]
module Foo6497 =
    let foo: Foo6497 = Foo6497.Foo Foo6496.foo
