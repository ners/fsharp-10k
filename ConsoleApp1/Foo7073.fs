namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7073 = Foo of Foo7072 | Bar

[<RequireQualifiedAccess>]
module Foo7073 =
    let foo: Foo7073 = Foo7073.Foo Foo7072.foo
