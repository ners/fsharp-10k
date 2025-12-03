namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6375 = Foo of Foo6374 | Bar

[<RequireQualifiedAccess>]
module Foo6375 =
    let foo: Foo6375 = Foo6375.Foo Foo6374.foo
