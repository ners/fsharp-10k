namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6384 = Foo of Foo6383 | Bar

[<RequireQualifiedAccess>]
module Foo6384 =
    let foo: Foo6384 = Foo6384.Foo Foo6383.foo
