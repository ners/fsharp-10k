namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo27 = Foo of Foo26 | Bar

[<RequireQualifiedAccess>]
module Foo27 =
    let foo: Foo27 = Foo27.Foo Foo26.foo
