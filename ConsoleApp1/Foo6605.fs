namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6605 = Foo of Foo6604 | Bar

[<RequireQualifiedAccess>]
module Foo6605 =
    let foo: Foo6605 = Foo6605.Foo Foo6604.foo
