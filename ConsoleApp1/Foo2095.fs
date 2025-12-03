namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2095 = Foo of Foo2094 | Bar

[<RequireQualifiedAccess>]
module Foo2095 =
    let foo: Foo2095 = Foo2095.Foo Foo2094.foo
