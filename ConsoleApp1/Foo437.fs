namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo437 = Foo of Foo436 | Bar

[<RequireQualifiedAccess>]
module Foo437 =
    let foo: Foo437 = Foo437.Foo Foo436.foo
