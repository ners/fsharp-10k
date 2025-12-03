namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6002 = Foo of Foo6001 | Bar

[<RequireQualifiedAccess>]
module Foo6002 =
    let foo: Foo6002 = Foo6002.Foo Foo6001.foo
