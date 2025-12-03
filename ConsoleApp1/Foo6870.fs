namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6870 = Foo of Foo6869 | Bar

[<RequireQualifiedAccess>]
module Foo6870 =
    let foo: Foo6870 = Foo6870.Foo Foo6869.foo
