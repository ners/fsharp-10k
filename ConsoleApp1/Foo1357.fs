namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1357 = Foo of Foo1356 | Bar

[<RequireQualifiedAccess>]
module Foo1357 =
    let foo: Foo1357 = Foo1357.Foo Foo1356.foo
