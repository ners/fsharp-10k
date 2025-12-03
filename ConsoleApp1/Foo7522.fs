namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7522 = Foo of Foo7521 | Bar

[<RequireQualifiedAccess>]
module Foo7522 =
    let foo: Foo7522 = Foo7522.Foo Foo7521.foo
