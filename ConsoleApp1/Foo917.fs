namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo917 = Foo of Foo916 | Bar

[<RequireQualifiedAccess>]
module Foo917 =
    let foo: Foo917 = Foo917.Foo Foo916.foo
