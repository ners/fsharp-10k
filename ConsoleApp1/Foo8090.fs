namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8090 = Foo of Foo8089 | Bar

[<RequireQualifiedAccess>]
module Foo8090 =
    let foo: Foo8090 = Foo8090.Foo Foo8089.foo
