namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1049 = Foo of Foo1048 | Bar

[<RequireQualifiedAccess>]
module Foo1049 =
    let foo: Foo1049 = Foo1049.Foo Foo1048.foo
