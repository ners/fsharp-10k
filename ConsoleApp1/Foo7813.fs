namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7813 = Foo of Foo7812 | Bar

[<RequireQualifiedAccess>]
module Foo7813 =
    let foo: Foo7813 = Foo7813.Foo Foo7812.foo
