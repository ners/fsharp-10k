namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8894 = Foo of Foo8893 | Bar

[<RequireQualifiedAccess>]
module Foo8894 =
    let foo: Foo8894 = Foo8894.Foo Foo8893.foo
