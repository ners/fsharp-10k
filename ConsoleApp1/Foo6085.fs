namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6085 = Foo of Foo6084 | Bar

[<RequireQualifiedAccess>]
module Foo6085 =
    let foo: Foo6085 = Foo6085.Foo Foo6084.foo
