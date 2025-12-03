namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1372 = Foo of Foo1371 | Bar

[<RequireQualifiedAccess>]
module Foo1372 =
    let foo: Foo1372 = Foo1372.Foo Foo1371.foo
