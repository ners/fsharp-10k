namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3371 = Foo of Foo3370 | Bar

[<RequireQualifiedAccess>]
module Foo3371 =
    let foo: Foo3371 = Foo3371.Foo Foo3370.foo
