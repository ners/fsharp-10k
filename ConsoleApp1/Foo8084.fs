namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8084 = Foo of Foo8083 | Bar

[<RequireQualifiedAccess>]
module Foo8084 =
    let foo: Foo8084 = Foo8084.Foo Foo8083.foo
