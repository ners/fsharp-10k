namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7540 = Foo of Foo7539 | Bar

[<RequireQualifiedAccess>]
module Foo7540 =
    let foo: Foo7540 = Foo7540.Foo Foo7539.foo
