namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7514 = Foo of Foo7513 | Bar

[<RequireQualifiedAccess>]
module Foo7514 =
    let foo: Foo7514 = Foo7514.Foo Foo7513.foo
