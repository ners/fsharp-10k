namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7102 = Foo of Foo7101 | Bar

[<RequireQualifiedAccess>]
module Foo7102 =
    let foo: Foo7102 = Foo7102.Foo Foo7101.foo
