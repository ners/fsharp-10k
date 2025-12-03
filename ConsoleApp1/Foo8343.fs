namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8343 = Foo of Foo8342 | Bar

[<RequireQualifiedAccess>]
module Foo8343 =
    let foo: Foo8343 = Foo8343.Foo Foo8342.foo
