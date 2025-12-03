namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo291 = Foo of Foo290 | Bar

[<RequireQualifiedAccess>]
module Foo291 =
    let foo: Foo291 = Foo291.Foo Foo290.foo
