namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6019 = Foo of Foo6018 | Bar

[<RequireQualifiedAccess>]
module Foo6019 =
    let foo: Foo6019 = Foo6019.Foo Foo6018.foo
