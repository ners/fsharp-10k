namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7097 = Foo of Foo7096 | Bar

[<RequireQualifiedAccess>]
module Foo7097 =
    let foo: Foo7097 = Foo7097.Foo Foo7096.foo
