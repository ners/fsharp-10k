namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6421 = Foo of Foo6420 | Bar

[<RequireQualifiedAccess>]
module Foo6421 =
    let foo: Foo6421 = Foo6421.Foo Foo6420.foo
