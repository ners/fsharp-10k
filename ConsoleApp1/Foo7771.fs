namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7771 = Foo of Foo7770 | Bar

[<RequireQualifiedAccess>]
module Foo7771 =
    let foo: Foo7771 = Foo7771.Foo Foo7770.foo
