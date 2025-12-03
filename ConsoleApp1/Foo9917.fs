namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9917 = Foo of Foo9916 | Bar

[<RequireQualifiedAccess>]
module Foo9917 =
    let foo: Foo9917 = Foo9917.Foo Foo9916.foo
