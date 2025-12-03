namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3172 = Foo of Foo3171 | Bar

[<RequireQualifiedAccess>]
module Foo3172 =
    let foo: Foo3172 = Foo3172.Foo Foo3171.foo
