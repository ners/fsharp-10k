namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3103 = Foo of Foo3102 | Bar

[<RequireQualifiedAccess>]
module Foo3103 =
    let foo: Foo3103 = Foo3103.Foo Foo3102.foo
