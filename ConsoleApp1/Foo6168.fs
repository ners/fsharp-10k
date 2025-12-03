namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6168 = Foo of Foo6167 | Bar

[<RequireQualifiedAccess>]
module Foo6168 =
    let foo: Foo6168 = Foo6168.Foo Foo6167.foo
