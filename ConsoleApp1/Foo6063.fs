namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6063 = Foo of Foo6062 | Bar

[<RequireQualifiedAccess>]
module Foo6063 =
    let foo: Foo6063 = Foo6063.Foo Foo6062.foo
