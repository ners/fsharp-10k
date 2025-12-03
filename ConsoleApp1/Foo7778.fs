namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7778 = Foo of Foo7777 | Bar

[<RequireQualifiedAccess>]
module Foo7778 =
    let foo: Foo7778 = Foo7778.Foo Foo7777.foo
