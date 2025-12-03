namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6167 = Foo of Foo6166 | Bar

[<RequireQualifiedAccess>]
module Foo6167 =
    let foo: Foo6167 = Foo6167.Foo Foo6166.foo
