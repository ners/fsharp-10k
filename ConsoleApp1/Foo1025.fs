namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1025 = Foo of Foo1024 | Bar

[<RequireQualifiedAccess>]
module Foo1025 =
    let foo: Foo1025 = Foo1025.Foo Foo1024.foo
