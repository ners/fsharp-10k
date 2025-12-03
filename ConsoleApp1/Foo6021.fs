namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6021 = Foo of Foo6020 | Bar

[<RequireQualifiedAccess>]
module Foo6021 =
    let foo: Foo6021 = Foo6021.Foo Foo6020.foo
