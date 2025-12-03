namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6160 = Foo of Foo6159 | Bar

[<RequireQualifiedAccess>]
module Foo6160 =
    let foo: Foo6160 = Foo6160.Foo Foo6159.foo
