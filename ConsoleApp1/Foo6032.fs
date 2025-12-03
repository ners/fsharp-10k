namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6032 = Foo of Foo6031 | Bar

[<RequireQualifiedAccess>]
module Foo6032 =
    let foo: Foo6032 = Foo6032.Foo Foo6031.foo
