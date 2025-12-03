namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8850 = Foo of Foo8849 | Bar

[<RequireQualifiedAccess>]
module Foo8850 =
    let foo: Foo8850 = Foo8850.Foo Foo8849.foo
