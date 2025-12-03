namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6585 = Foo of Foo6584 | Bar

[<RequireQualifiedAccess>]
module Foo6585 =
    let foo: Foo6585 = Foo6585.Foo Foo6584.foo
