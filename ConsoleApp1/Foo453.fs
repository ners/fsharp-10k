namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo453 = Foo of Foo452 | Bar

[<RequireQualifiedAccess>]
module Foo453 =
    let foo: Foo453 = Foo453.Foo Foo452.foo
