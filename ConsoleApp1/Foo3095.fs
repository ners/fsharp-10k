namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3095 = Foo of Foo3094 | Bar

[<RequireQualifiedAccess>]
module Foo3095 =
    let foo: Foo3095 = Foo3095.Foo Foo3094.foo
