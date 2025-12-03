namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7683 = Foo of Foo7682 | Bar

[<RequireQualifiedAccess>]
module Foo7683 =
    let foo: Foo7683 = Foo7683.Foo Foo7682.foo
