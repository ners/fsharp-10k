namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo101 = Foo of Foo100 | Bar

[<RequireQualifiedAccess>]
module Foo101 =
    let foo: Foo101 = Foo101.Foo Foo100.foo
