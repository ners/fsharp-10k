namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6620 = Foo of Foo6619 | Bar

[<RequireQualifiedAccess>]
module Foo6620 =
    let foo: Foo6620 = Foo6620.Foo Foo6619.foo
