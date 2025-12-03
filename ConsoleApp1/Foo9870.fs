namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9870 = Foo of Foo9869 | Bar

[<RequireQualifiedAccess>]
module Foo9870 =
    let foo: Foo9870 = Foo9870.Foo Foo9869.foo
