namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6327 = Foo of Foo6326 | Bar

[<RequireQualifiedAccess>]
module Foo6327 =
    let foo: Foo6327 = Foo6327.Foo Foo6326.foo
