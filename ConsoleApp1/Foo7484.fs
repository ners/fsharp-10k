namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7484 = Foo of Foo7483 | Bar

[<RequireQualifiedAccess>]
module Foo7484 =
    let foo: Foo7484 = Foo7484.Foo Foo7483.foo
