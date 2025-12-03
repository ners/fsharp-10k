namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3324 = Foo of Foo3323 | Bar

[<RequireQualifiedAccess>]
module Foo3324 =
    let foo: Foo3324 = Foo3324.Foo Foo3323.foo
