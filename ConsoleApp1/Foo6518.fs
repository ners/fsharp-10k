namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6518 = Foo of Foo6517 | Bar

[<RequireQualifiedAccess>]
module Foo6518 =
    let foo: Foo6518 = Foo6518.Foo Foo6517.foo
