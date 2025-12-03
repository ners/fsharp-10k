namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1202 = Foo of Foo1201 | Bar

[<RequireQualifiedAccess>]
module Foo1202 =
    let foo: Foo1202 = Foo1202.Foo Foo1201.foo
