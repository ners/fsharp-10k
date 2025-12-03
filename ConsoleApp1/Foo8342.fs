namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8342 = Foo of Foo8341 | Bar

[<RequireQualifiedAccess>]
module Foo8342 =
    let foo: Foo8342 = Foo8342.Foo Foo8341.foo
