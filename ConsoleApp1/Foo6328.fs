namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6328 = Foo of Foo6327 | Bar

[<RequireQualifiedAccess>]
module Foo6328 =
    let foo: Foo6328 = Foo6328.Foo Foo6327.foo
