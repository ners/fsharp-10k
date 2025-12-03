namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6594 = Foo of Foo6593 | Bar

[<RequireQualifiedAccess>]
module Foo6594 =
    let foo: Foo6594 = Foo6594.Foo Foo6593.foo
