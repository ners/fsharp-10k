namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6669 = Foo of Foo6668 | Bar

[<RequireQualifiedAccess>]
module Foo6669 =
    let foo: Foo6669 = Foo6669.Foo Foo6668.foo
