namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5024 = Foo of Foo5023 | Bar

[<RequireQualifiedAccess>]
module Foo5024 =
    let foo: Foo5024 = Foo5024.Foo Foo5023.foo
