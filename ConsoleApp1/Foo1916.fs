namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1916 = Foo of Foo1915 | Bar

[<RequireQualifiedAccess>]
module Foo1916 =
    let foo: Foo1916 = Foo1916.Foo Foo1915.foo
