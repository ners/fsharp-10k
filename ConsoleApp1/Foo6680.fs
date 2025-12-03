namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6680 = Foo of Foo6679 | Bar

[<RequireQualifiedAccess>]
module Foo6680 =
    let foo: Foo6680 = Foo6680.Foo Foo6679.foo
