namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo206 = Foo of Foo205 | Bar

[<RequireQualifiedAccess>]
module Foo206 =
    let foo: Foo206 = Foo206.Foo Foo205.foo
