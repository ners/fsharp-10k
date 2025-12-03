namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo28 = Foo of Foo27 | Bar

[<RequireQualifiedAccess>]
module Foo28 =
    let foo: Foo28 = Foo28.Foo Foo27.foo
