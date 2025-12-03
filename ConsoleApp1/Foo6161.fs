namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6161 = Foo of Foo6160 | Bar

[<RequireQualifiedAccess>]
module Foo6161 =
    let foo: Foo6161 = Foo6161.Foo Foo6160.foo
