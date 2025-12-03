namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3323 = Foo of Foo3322 | Bar

[<RequireQualifiedAccess>]
module Foo3323 =
    let foo: Foo3323 = Foo3323.Foo Foo3322.foo
