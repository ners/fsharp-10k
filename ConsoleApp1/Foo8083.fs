namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8083 = Foo of Foo8082 | Bar

[<RequireQualifiedAccess>]
module Foo8083 =
    let foo: Foo8083 = Foo8083.Foo Foo8082.foo
