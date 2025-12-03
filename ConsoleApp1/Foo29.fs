namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo29 = Foo of Foo28 | Bar

[<RequireQualifiedAccess>]
module Foo29 =
    let foo: Foo29 = Foo29.Foo Foo28.foo
