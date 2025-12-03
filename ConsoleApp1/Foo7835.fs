namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7835 = Foo of Foo7834 | Bar

[<RequireQualifiedAccess>]
module Foo7835 =
    let foo: Foo7835 = Foo7835.Foo Foo7834.foo
