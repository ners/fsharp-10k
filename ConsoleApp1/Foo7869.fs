namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7869 = Foo of Foo7868 | Bar

[<RequireQualifiedAccess>]
module Foo7869 =
    let foo: Foo7869 = Foo7869.Foo Foo7868.foo
