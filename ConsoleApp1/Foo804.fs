namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo804 = Foo of Foo803 | Bar

[<RequireQualifiedAccess>]
module Foo804 =
    let foo: Foo804 = Foo804.Foo Foo803.foo
