namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7030 = Foo of Foo7029 | Bar

[<RequireQualifiedAccess>]
module Foo7030 =
    let foo: Foo7030 = Foo7030.Foo Foo7029.foo
