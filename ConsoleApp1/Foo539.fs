namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo539 = Foo of Foo538 | Bar

[<RequireQualifiedAccess>]
module Foo539 =
    let foo: Foo539 = Foo539.Foo Foo538.foo
