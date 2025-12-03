namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo297 = Foo of Foo296 | Bar

[<RequireQualifiedAccess>]
module Foo297 =
    let foo: Foo297 = Foo297.Foo Foo296.foo
