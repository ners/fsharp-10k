namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9232 = Foo of Foo9231 | Bar

[<RequireQualifiedAccess>]
module Foo9232 =
    let foo: Foo9232 = Foo9232.Foo Foo9231.foo
