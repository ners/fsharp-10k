namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7467 = Foo of Foo7466 | Bar

[<RequireQualifiedAccess>]
module Foo7467 =
    let foo: Foo7467 = Foo7467.Foo Foo7466.foo
