namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo172 = Foo of Foo171 | Bar

[<RequireQualifiedAccess>]
module Foo172 =
    let foo: Foo172 = Foo172.Foo Foo171.foo
