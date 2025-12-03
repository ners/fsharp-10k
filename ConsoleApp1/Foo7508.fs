namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7508 = Foo of Foo7507 | Bar

[<RequireQualifiedAccess>]
module Foo7508 =
    let foo: Foo7508 = Foo7508.Foo Foo7507.foo
