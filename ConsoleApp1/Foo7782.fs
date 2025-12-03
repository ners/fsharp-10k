namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7782 = Foo of Foo7781 | Bar

[<RequireQualifiedAccess>]
module Foo7782 =
    let foo: Foo7782 = Foo7782.Foo Foo7781.foo
