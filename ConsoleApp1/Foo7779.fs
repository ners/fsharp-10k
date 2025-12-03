namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7779 = Foo of Foo7778 | Bar

[<RequireQualifiedAccess>]
module Foo7779 =
    let foo: Foo7779 = Foo7779.Foo Foo7778.foo
