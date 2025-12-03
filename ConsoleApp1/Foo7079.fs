namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7079 = Foo of Foo7078 | Bar

[<RequireQualifiedAccess>]
module Foo7079 =
    let foo: Foo7079 = Foo7079.Foo Foo7078.foo
