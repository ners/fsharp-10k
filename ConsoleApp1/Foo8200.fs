namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8200 = Foo of Foo8199 | Bar

[<RequireQualifiedAccess>]
module Foo8200 =
    let foo: Foo8200 = Foo8200.Foo Foo8199.foo
