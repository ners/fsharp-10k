namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9871 = Foo of Foo9870 | Bar

[<RequireQualifiedAccess>]
module Foo9871 =
    let foo: Foo9871 = Foo9871.Foo Foo9870.foo
