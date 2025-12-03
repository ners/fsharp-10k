namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7786 = Foo of Foo7785 | Bar

[<RequireQualifiedAccess>]
module Foo7786 =
    let foo: Foo7786 = Foo7786.Foo Foo7785.foo
