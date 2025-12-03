namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7839 = Foo of Foo7838 | Bar

[<RequireQualifiedAccess>]
module Foo7839 =
    let foo: Foo7839 = Foo7839.Foo Foo7838.foo
