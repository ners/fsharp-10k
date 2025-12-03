namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3916 = Foo of Foo3915 | Bar

[<RequireQualifiedAccess>]
module Foo3916 =
    let foo: Foo3916 = Foo3916.Foo Foo3915.foo
