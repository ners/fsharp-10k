namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3198 = Foo of Foo3197 | Bar

[<RequireQualifiedAccess>]
module Foo3198 =
    let foo: Foo3198 = Foo3198.Foo Foo3197.foo
