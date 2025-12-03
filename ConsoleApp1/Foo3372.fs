namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3372 = Foo of Foo3371 | Bar

[<RequireQualifiedAccess>]
module Foo3372 =
    let foo: Foo3372 = Foo3372.Foo Foo3371.foo
