namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo250 = Foo of Foo249 | Bar

[<RequireQualifiedAccess>]
module Foo250 =
    let foo: Foo250 = Foo250.Foo Foo249.foo
