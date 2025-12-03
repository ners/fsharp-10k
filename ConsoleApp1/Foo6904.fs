namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6904 = Foo of Foo6903 | Bar

[<RequireQualifiedAccess>]
module Foo6904 =
    let foo: Foo6904 = Foo6904.Foo Foo6903.foo
