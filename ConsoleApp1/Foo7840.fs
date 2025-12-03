namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7840 = Foo of Foo7839 | Bar

[<RequireQualifiedAccess>]
module Foo7840 =
    let foo: Foo7840 = Foo7840.Foo Foo7839.foo
