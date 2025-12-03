namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6251 = Foo of Foo6250 | Bar

[<RequireQualifiedAccess>]
module Foo6251 =
    let foo: Foo6251 = Foo6251.Foo Foo6250.foo
