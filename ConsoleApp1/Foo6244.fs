namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6244 = Foo of Foo6243 | Bar

[<RequireQualifiedAccess>]
module Foo6244 =
    let foo: Foo6244 = Foo6244.Foo Foo6243.foo
