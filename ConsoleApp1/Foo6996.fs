namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6996 = Foo of Foo6995 | Bar

[<RequireQualifiedAccess>]
module Foo6996 =
    let foo: Foo6996 = Foo6996.Foo Foo6995.foo
