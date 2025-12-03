namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6218 = Foo of Foo6217 | Bar

[<RequireQualifiedAccess>]
module Foo6218 =
    let foo: Foo6218 = Foo6218.Foo Foo6217.foo
