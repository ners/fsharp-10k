namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3078 = Foo of Foo3077 | Bar

[<RequireQualifiedAccess>]
module Foo3078 =
    let foo: Foo3078 = Foo3078.Foo Foo3077.foo
