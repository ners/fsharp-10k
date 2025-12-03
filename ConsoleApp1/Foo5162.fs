namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5162 = Foo of Foo5161 | Bar

[<RequireQualifiedAccess>]
module Foo5162 =
    let foo: Foo5162 = Foo5162.Foo Foo5161.foo
