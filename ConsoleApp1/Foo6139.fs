namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6139 = Foo of Foo6138 | Bar

[<RequireQualifiedAccess>]
module Foo6139 =
    let foo: Foo6139 = Foo6139.Foo Foo6138.foo
