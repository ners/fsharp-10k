namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7738 = Foo of Foo7737 | Bar

[<RequireQualifiedAccess>]
module Foo7738 =
    let foo: Foo7738 = Foo7738.Foo Foo7737.foo
