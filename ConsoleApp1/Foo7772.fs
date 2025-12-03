namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7772 = Foo of Foo7771 | Bar

[<RequireQualifiedAccess>]
module Foo7772 =
    let foo: Foo7772 = Foo7772.Foo Foo7771.foo
