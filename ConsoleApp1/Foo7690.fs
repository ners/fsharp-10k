namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7690 = Foo of Foo7689 | Bar

[<RequireQualifiedAccess>]
module Foo7690 =
    let foo: Foo7690 = Foo7690.Foo Foo7689.foo
