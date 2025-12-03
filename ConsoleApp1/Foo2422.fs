namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2422 = Foo of Foo2421 | Bar

[<RequireQualifiedAccess>]
module Foo2422 =
    let foo: Foo2422 = Foo2422.Foo Foo2421.foo
