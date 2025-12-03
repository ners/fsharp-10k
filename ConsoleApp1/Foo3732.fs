namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3732 = Foo of Foo3731 | Bar

[<RequireQualifiedAccess>]
module Foo3732 =
    let foo: Foo3732 = Foo3732.Foo Foo3731.foo
