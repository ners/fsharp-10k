namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9872 = Foo of Foo9871 | Bar

[<RequireQualifiedAccess>]
module Foo9872 =
    let foo: Foo9872 = Foo9872.Foo Foo9871.foo
