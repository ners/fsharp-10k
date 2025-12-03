namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6558 = Foo of Foo6557 | Bar

[<RequireQualifiedAccess>]
module Foo6558 =
    let foo: Foo6558 = Foo6558.Foo Foo6557.foo
