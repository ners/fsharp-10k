namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo242 = Foo of Foo241 | Bar

[<RequireQualifiedAccess>]
module Foo242 =
    let foo: Foo242 = Foo242.Foo Foo241.foo
