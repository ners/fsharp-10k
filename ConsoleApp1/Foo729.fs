namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo729 = Foo of Foo728 | Bar

[<RequireQualifiedAccess>]
module Foo729 =
    let foo: Foo729 = Foo729.Foo Foo728.foo
