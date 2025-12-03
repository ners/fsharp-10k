namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7190 = Foo of Foo7189 | Bar

[<RequireQualifiedAccess>]
module Foo7190 =
    let foo: Foo7190 = Foo7190.Foo Foo7189.foo
