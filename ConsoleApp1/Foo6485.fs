namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6485 = Foo of Foo6484 | Bar

[<RequireQualifiedAccess>]
module Foo6485 =
    let foo: Foo6485 = Foo6485.Foo Foo6484.foo
