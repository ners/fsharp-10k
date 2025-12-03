namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8600 = Foo of Foo8599 | Bar

[<RequireQualifiedAccess>]
module Foo8600 =
    let foo: Foo8600 = Foo8600.Foo Foo8599.foo
