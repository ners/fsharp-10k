namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7223 = Foo of Foo7222 | Bar

[<RequireQualifiedAccess>]
module Foo7223 =
    let foo: Foo7223 = Foo7223.Foo Foo7222.foo
