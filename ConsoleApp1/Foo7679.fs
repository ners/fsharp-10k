namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7679 = Foo of Foo7678 | Bar

[<RequireQualifiedAccess>]
module Foo7679 =
    let foo: Foo7679 = Foo7679.Foo Foo7678.foo
