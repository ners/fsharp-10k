namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo540 = Foo of Foo539 | Bar

[<RequireQualifiedAccess>]
module Foo540 =
    let foo: Foo540 = Foo540.Foo Foo539.foo
