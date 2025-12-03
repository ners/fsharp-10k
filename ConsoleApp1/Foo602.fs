namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo602 = Foo of Foo601 | Bar

[<RequireQualifiedAccess>]
module Foo602 =
    let foo: Foo602 = Foo602.Foo Foo601.foo
