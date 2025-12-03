namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3185 = Foo of Foo3184 | Bar

[<RequireQualifiedAccess>]
module Foo3185 =
    let foo: Foo3185 = Foo3185.Foo Foo3184.foo
