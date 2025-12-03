namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6513 = Foo of Foo6512 | Bar

[<RequireQualifiedAccess>]
module Foo6513 =
    let foo: Foo6513 = Foo6513.Foo Foo6512.foo
