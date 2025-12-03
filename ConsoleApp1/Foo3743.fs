namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3743 = Foo of Foo3742 | Bar

[<RequireQualifiedAccess>]
module Foo3743 =
    let foo: Foo3743 = Foo3743.Foo Foo3742.foo
