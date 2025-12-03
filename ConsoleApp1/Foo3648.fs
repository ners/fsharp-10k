namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3648 = Foo of Foo3647 | Bar

[<RequireQualifiedAccess>]
module Foo3648 =
    let foo: Foo3648 = Foo3648.Foo Foo3647.foo
