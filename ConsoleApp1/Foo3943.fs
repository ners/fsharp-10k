namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3943 = Foo of Foo3942 | Bar

[<RequireQualifiedAccess>]
module Foo3943 =
    let foo: Foo3943 = Foo3943.Foo Foo3942.foo
