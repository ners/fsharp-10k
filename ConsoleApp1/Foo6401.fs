namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6401 = Foo of Foo6400 | Bar

[<RequireQualifiedAccess>]
module Foo6401 =
    let foo: Foo6401 = Foo6401.Foo Foo6400.foo
