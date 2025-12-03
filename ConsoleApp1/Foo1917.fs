namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1917 = Foo of Foo1916 | Bar

[<RequireQualifiedAccess>]
module Foo1917 =
    let foo: Foo1917 = Foo1917.Foo Foo1916.foo
