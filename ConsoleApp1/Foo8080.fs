namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8080 = Foo of Foo8079 | Bar

[<RequireQualifiedAccess>]
module Foo8080 =
    let foo: Foo8080 = Foo8080.Foo Foo8079.foo
