namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7637 = Foo of Foo7636 | Bar

[<RequireQualifiedAccess>]
module Foo7637 =
    let foo: Foo7637 = Foo7637.Foo Foo7636.foo
