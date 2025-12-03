namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo117 = Foo of Foo116 | Bar

[<RequireQualifiedAccess>]
module Foo117 =
    let foo: Foo117 = Foo117.Foo Foo116.foo
