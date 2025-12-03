namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo454 = Foo of Foo453 | Bar

[<RequireQualifiedAccess>]
module Foo454 =
    let foo: Foo454 = Foo454.Foo Foo453.foo
