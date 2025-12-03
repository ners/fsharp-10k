namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo908 = Foo of Foo907 | Bar

[<RequireQualifiedAccess>]
module Foo908 =
    let foo: Foo908 = Foo908.Foo Foo907.foo
