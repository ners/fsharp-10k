namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7361 = Foo of Foo7360 | Bar

[<RequireQualifiedAccess>]
module Foo7361 =
    let foo: Foo7361 = Foo7361.Foo Foo7360.foo
