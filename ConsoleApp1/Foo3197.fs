namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3197 = Foo of Foo3196 | Bar

[<RequireQualifiedAccess>]
module Foo3197 =
    let foo: Foo3197 = Foo3197.Foo Foo3196.foo
