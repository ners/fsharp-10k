namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6300 = Foo of Foo6299 | Bar

[<RequireQualifiedAccess>]
module Foo6300 =
    let foo: Foo6300 = Foo6300.Foo Foo6299.foo
