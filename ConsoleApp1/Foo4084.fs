namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4084 = Foo of Foo4083 | Bar

[<RequireQualifiedAccess>]
module Foo4084 =
    let foo: Foo4084 = Foo4084.Foo Foo4083.foo
