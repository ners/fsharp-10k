namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6201 = Foo of Foo6200 | Bar

[<RequireQualifiedAccess>]
module Foo6201 =
    let foo: Foo6201 = Foo6201.Foo Foo6200.foo
