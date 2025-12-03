namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6020 = Foo of Foo6019 | Bar

[<RequireQualifiedAccess>]
module Foo6020 =
    let foo: Foo6020 = Foo6020.Foo Foo6019.foo
