namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6245 = Foo of Foo6244 | Bar

[<RequireQualifiedAccess>]
module Foo6245 =
    let foo: Foo6245 = Foo6245.Foo Foo6244.foo
