namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo876 = Foo of Foo875 | Bar

[<RequireQualifiedAccess>]
module Foo876 =
    let foo: Foo876 = Foo876.Foo Foo875.foo
