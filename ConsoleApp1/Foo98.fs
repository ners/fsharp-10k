namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo98 = Foo of Foo97 | Bar

[<RequireQualifiedAccess>]
module Foo98 =
    let foo: Foo98 = Foo98.Foo Foo97.foo
