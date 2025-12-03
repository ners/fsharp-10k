namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7746 = Foo of Foo7745 | Bar

[<RequireQualifiedAccess>]
module Foo7746 =
    let foo: Foo7746 = Foo7746.Foo Foo7745.foo
