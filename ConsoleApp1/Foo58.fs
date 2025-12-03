namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo58 = Foo of Foo57 | Bar

[<RequireQualifiedAccess>]
module Foo58 =
    let foo: Foo58 = Foo58.Foo Foo57.foo
