namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo805 = Foo of Foo804 | Bar

[<RequireQualifiedAccess>]
module Foo805 =
    let foo: Foo805 = Foo805.Foo Foo804.foo
