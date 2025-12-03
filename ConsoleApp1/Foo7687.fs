namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7687 = Foo of Foo7686 | Bar

[<RequireQualifiedAccess>]
module Foo7687 =
    let foo: Foo7687 = Foo7687.Foo Foo7686.foo
