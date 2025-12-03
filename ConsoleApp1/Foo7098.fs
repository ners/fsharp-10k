namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7098 = Foo of Foo7097 | Bar

[<RequireQualifiedAccess>]
module Foo7098 =
    let foo: Foo7098 = Foo7098.Foo Foo7097.foo
