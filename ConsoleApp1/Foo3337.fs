namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3337 = Foo of Foo3336 | Bar

[<RequireQualifiedAccess>]
module Foo3337 =
    let foo: Foo3337 = Foo3337.Foo Foo3336.foo
