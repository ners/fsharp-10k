namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1024 = Foo of Foo1023 | Bar

[<RequireQualifiedAccess>]
module Foo1024 =
    let foo: Foo1024 = Foo1024.Foo Foo1023.foo
