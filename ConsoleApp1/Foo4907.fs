namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4907 = Foo of Foo4906 | Bar

[<RequireQualifiedAccess>]
module Foo4907 =
    let foo: Foo4907 = Foo4907.Foo Foo4906.foo
