namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7774 = Foo of Foo7773 | Bar

[<RequireQualifiedAccess>]
module Foo7774 =
    let foo: Foo7774 = Foo7774.Foo Foo7773.foo
