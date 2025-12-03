namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3933 = Foo of Foo3932 | Bar

[<RequireQualifiedAccess>]
module Foo3933 =
    let foo: Foo3933 = Foo3933.Foo Foo3932.foo
