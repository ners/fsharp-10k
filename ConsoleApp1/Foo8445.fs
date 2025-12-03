namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8445 = Foo of Foo8444 | Bar

[<RequireQualifiedAccess>]
module Foo8445 =
    let foo: Foo8445 = Foo8445.Foo Foo8444.foo
