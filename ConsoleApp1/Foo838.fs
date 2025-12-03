namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo838 = Foo of Foo837 | Bar

[<RequireQualifiedAccess>]
module Foo838 =
    let foo: Foo838 = Foo838.Foo Foo837.foo
