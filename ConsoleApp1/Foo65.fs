namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo65 = Foo of Foo64 | Bar

[<RequireQualifiedAccess>]
module Foo65 =
    let foo: Foo65 = Foo65.Foo Foo64.foo
