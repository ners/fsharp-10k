namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8955 = Foo of Foo8954 | Bar

[<RequireQualifiedAccess>]
module Foo8955 =
    let foo: Foo8955 = Foo8955.Foo Foo8954.foo
