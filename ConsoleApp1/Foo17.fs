namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo17 = Foo of Foo16 | Bar

[<RequireQualifiedAccess>]
module Foo17 =
    let foo: Foo17 = Foo17.Foo Foo16.foo
