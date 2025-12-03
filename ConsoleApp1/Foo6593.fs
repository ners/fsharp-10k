namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6593 = Foo of Foo6592 | Bar

[<RequireQualifiedAccess>]
module Foo6593 =
    let foo: Foo6593 = Foo6593.Foo Foo6592.foo
