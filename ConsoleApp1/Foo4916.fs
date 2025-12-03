namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4916 = Foo of Foo4915 | Bar

[<RequireQualifiedAccess>]
module Foo4916 =
    let foo: Foo4916 = Foo4916.Foo Foo4915.foo
