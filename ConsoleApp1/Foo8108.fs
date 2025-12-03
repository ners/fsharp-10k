namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8108 = Foo of Foo8107 | Bar

[<RequireQualifiedAccess>]
module Foo8108 =
    let foo: Foo8108 = Foo8108.Foo Foo8107.foo
