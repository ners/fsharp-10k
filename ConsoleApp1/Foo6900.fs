namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6900 = Foo of Foo6899 | Bar

[<RequireQualifiedAccess>]
module Foo6900 =
    let foo: Foo6900 = Foo6900.Foo Foo6899.foo
