namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo938 = Foo of Foo937 | Bar

[<RequireQualifiedAccess>]
module Foo938 =
    let foo: Foo938 = Foo938.Foo Foo937.foo
