namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo907 = Foo of Foo906 | Bar

[<RequireQualifiedAccess>]
module Foo907 =
    let foo: Foo907 = Foo907.Foo Foo906.foo
