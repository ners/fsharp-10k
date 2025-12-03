namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo872 = Foo of Foo871 | Bar

[<RequireQualifiedAccess>]
module Foo872 =
    let foo: Foo872 = Foo872.Foo Foo871.foo
