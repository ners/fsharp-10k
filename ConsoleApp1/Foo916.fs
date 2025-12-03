namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo916 = Foo of Foo915 | Bar

[<RequireQualifiedAccess>]
module Foo916 =
    let foo: Foo916 = Foo916.Foo Foo915.foo
