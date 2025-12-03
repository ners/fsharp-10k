namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7568 = Foo of Foo7567 | Bar

[<RequireQualifiedAccess>]
module Foo7568 =
    let foo: Foo7568 = Foo7568.Foo Foo7567.foo
