namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3229 = Foo of Foo3228 | Bar

[<RequireQualifiedAccess>]
module Foo3229 =
    let foo: Foo3229 = Foo3229.Foo Foo3228.foo
