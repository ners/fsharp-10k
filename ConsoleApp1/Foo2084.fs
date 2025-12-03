namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2084 = Foo of Foo2083 | Bar

[<RequireQualifiedAccess>]
module Foo2084 =
    let foo: Foo2084 = Foo2084.Foo Foo2083.foo
