namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6122 = Foo of Foo6121 | Bar

[<RequireQualifiedAccess>]
module Foo6122 =
    let foo: Foo6122 = Foo6122.Foo Foo6121.foo
