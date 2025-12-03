namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6477 = Foo of Foo6476 | Bar

[<RequireQualifiedAccess>]
module Foo6477 =
    let foo: Foo6477 = Foo6477.Foo Foo6476.foo
