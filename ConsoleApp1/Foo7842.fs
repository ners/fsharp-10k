namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7842 = Foo of Foo7841 | Bar

[<RequireQualifiedAccess>]
module Foo7842 =
    let foo: Foo7842 = Foo7842.Foo Foo7841.foo
