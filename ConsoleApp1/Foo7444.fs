namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7444 = Foo of Foo7443 | Bar

[<RequireQualifiedAccess>]
module Foo7444 =
    let foo: Foo7444 = Foo7444.Foo Foo7443.foo
