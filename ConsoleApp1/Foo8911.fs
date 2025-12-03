namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8911 = Foo of Foo8910 | Bar

[<RequireQualifiedAccess>]
module Foo8911 =
    let foo: Foo8911 = Foo8911.Foo Foo8910.foo
