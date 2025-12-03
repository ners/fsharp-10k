namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo290 = Foo of Foo289 | Bar

[<RequireQualifiedAccess>]
module Foo290 =
    let foo: Foo290 = Foo290.Foo Foo289.foo
