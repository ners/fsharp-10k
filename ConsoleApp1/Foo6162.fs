namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6162 = Foo of Foo6161 | Bar

[<RequireQualifiedAccess>]
module Foo6162 =
    let foo: Foo6162 = Foo6162.Foo Foo6161.foo
