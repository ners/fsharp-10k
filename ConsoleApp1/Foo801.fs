namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo801 = Foo of Foo800 | Bar

[<RequireQualifiedAccess>]
module Foo801 =
    let foo: Foo801 = Foo801.Foo Foo800.foo
