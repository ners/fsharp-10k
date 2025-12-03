namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6894 = Foo of Foo6893 | Bar

[<RequireQualifiedAccess>]
module Foo6894 =
    let foo: Foo6894 = Foo6894.Foo Foo6893.foo
