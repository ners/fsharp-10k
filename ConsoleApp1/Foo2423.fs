namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2423 = Foo of Foo2422 | Bar

[<RequireQualifiedAccess>]
module Foo2423 =
    let foo: Foo2423 = Foo2423.Foo Foo2422.foo
