namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7986 = Foo of Foo7985 | Bar

[<RequireQualifiedAccess>]
module Foo7986 =
    let foo: Foo7986 = Foo7986.Foo Foo7985.foo
