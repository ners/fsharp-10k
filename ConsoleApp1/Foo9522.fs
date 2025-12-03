namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9522 = Foo of Foo9521 | Bar

[<RequireQualifiedAccess>]
module Foo9522 =
    let foo: Foo9522 = Foo9522.Foo Foo9521.foo
