namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6508 = Foo of Foo6507 | Bar

[<RequireQualifiedAccess>]
module Foo6508 =
    let foo: Foo6508 = Foo6508.Foo Foo6507.foo
