namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7362 = Foo of Foo7361 | Bar

[<RequireQualifiedAccess>]
module Foo7362 =
    let foo: Foo7362 = Foo7362.Foo Foo7361.foo
