namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2915 = Foo of Foo2914 | Bar

[<RequireQualifiedAccess>]
module Foo2915 =
    let foo: Foo2915 = Foo2915.Foo Foo2914.foo
