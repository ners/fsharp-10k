namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8081 = Foo of Foo8080 | Bar

[<RequireQualifiedAccess>]
module Foo8081 =
    let foo: Foo8081 = Foo8081.Foo Foo8080.foo
