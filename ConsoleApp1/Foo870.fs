namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo870 = Foo of Foo869 | Bar

[<RequireQualifiedAccess>]
module Foo870 =
    let foo: Foo870 = Foo870.Foo Foo869.foo
