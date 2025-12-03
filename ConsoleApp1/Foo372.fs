namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo372 = Foo of Foo371 | Bar

[<RequireQualifiedAccess>]
module Foo372 =
    let foo: Foo372 = Foo372.Foo Foo371.foo
