namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7891 = Foo of Foo7890 | Bar

[<RequireQualifiedAccess>]
module Foo7891 =
    let foo: Foo7891 = Foo7891.Foo Foo7890.foo
