namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3332 = Foo of Foo3331 | Bar

[<RequireQualifiedAccess>]
module Foo3332 =
    let foo: Foo3332 = Foo3332.Foo Foo3331.foo
