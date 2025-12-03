namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4915 = Foo of Foo4914 | Bar

[<RequireQualifiedAccess>]
module Foo4915 =
    let foo: Foo4915 = Foo4915.Foo Foo4914.foo
