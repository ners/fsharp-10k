namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7105 = Foo of Foo7104 | Bar

[<RequireQualifiedAccess>]
module Foo7105 =
    let foo: Foo7105 = Foo7105.Foo Foo7104.foo
