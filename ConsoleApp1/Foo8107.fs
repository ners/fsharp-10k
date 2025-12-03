namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8107 = Foo of Foo8106 | Bar

[<RequireQualifiedAccess>]
module Foo8107 =
    let foo: Foo8107 = Foo8107.Foo Foo8106.foo
