namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6916 = Foo of Foo6915 | Bar

[<RequireQualifiedAccess>]
module Foo6916 =
    let foo: Foo6916 = Foo6916.Foo Foo6915.foo
