namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7242 = Foo of Foo7241 | Bar

[<RequireQualifiedAccess>]
module Foo7242 =
    let foo: Foo7242 = Foo7242.Foo Foo7241.foo
