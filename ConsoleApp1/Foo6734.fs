namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6734 = Foo of Foo6733 | Bar

[<RequireQualifiedAccess>]
module Foo6734 =
    let foo: Foo6734 = Foo6734.Foo Foo6733.foo
