namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7727 = Foo of Foo7726 | Bar

[<RequireQualifiedAccess>]
module Foo7727 =
    let foo: Foo7727 = Foo7727.Foo Foo7726.foo
