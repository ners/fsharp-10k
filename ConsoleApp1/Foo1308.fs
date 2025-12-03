namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1308 = Foo of Foo1307 | Bar

[<RequireQualifiedAccess>]
module Foo1308 =
    let foo: Foo1308 = Foo1308.Foo Foo1307.foo
