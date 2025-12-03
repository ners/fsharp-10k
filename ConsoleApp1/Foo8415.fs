namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8415 = Foo of Foo8414 | Bar

[<RequireQualifiedAccess>]
module Foo8415 =
    let foo: Foo8415 = Foo8415.Foo Foo8414.foo
