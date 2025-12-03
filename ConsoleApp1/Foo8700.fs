namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8700 = Foo of Foo8699 | Bar

[<RequireQualifiedAccess>]
module Foo8700 =
    let foo: Foo8700 = Foo8700.Foo Foo8699.foo
