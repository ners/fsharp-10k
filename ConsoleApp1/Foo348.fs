namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo348 = Foo of Foo347 | Bar

[<RequireQualifiedAccess>]
module Foo348 =
    let foo: Foo348 = Foo348.Foo Foo347.foo
