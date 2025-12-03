namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8309 = Foo of Foo8308 | Bar

[<RequireQualifiedAccess>]
module Foo8309 =
    let foo: Foo8309 = Foo8309.Foo Foo8308.foo
