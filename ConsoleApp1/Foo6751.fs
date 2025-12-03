namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6751 = Foo of Foo6750 | Bar

[<RequireQualifiedAccess>]
module Foo6751 =
    let foo: Foo6751 = Foo6751.Foo Foo6750.foo
