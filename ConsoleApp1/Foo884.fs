namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo884 = Foo of Foo883 | Bar

[<RequireQualifiedAccess>]
module Foo884 =
    let foo: Foo884 = Foo884.Foo Foo883.foo
