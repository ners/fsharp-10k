namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8506 = Foo of Foo8505 | Bar

[<RequireQualifiedAccess>]
module Foo8506 =
    let foo: Foo8506 = Foo8506.Foo Foo8505.foo
