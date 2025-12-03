namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3128 = Foo of Foo3127 | Bar

[<RequireQualifiedAccess>]
module Foo3128 =
    let foo: Foo3128 = Foo3128.Foo Foo3127.foo
