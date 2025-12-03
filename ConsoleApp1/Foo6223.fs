namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6223 = Foo of Foo6222 | Bar

[<RequireQualifiedAccess>]
module Foo6223 =
    let foo: Foo6223 = Foo6223.Foo Foo6222.foo
