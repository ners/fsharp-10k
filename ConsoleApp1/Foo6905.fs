namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6905 = Foo of Foo6904 | Bar

[<RequireQualifiedAccess>]
module Foo6905 =
    let foo: Foo6905 = Foo6905.Foo Foo6904.foo
