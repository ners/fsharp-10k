namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4908 = Foo of Foo4907 | Bar

[<RequireQualifiedAccess>]
module Foo4908 =
    let foo: Foo4908 = Foo4908.Foo Foo4907.foo
