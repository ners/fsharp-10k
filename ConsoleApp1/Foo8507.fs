namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8507 = Foo of Foo8506 | Bar

[<RequireQualifiedAccess>]
module Foo8507 =
    let foo: Foo8507 = Foo8507.Foo Foo8506.foo
