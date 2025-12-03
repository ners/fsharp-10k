namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7677 = Foo of Foo7676 | Bar

[<RequireQualifiedAccess>]
module Foo7677 =
    let foo: Foo7677 = Foo7677.Foo Foo7676.foo
