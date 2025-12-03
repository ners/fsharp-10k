namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6156 = Foo of Foo6155 | Bar

[<RequireQualifiedAccess>]
module Foo6156 =
    let foo: Foo6156 = Foo6156.Foo Foo6155.foo
