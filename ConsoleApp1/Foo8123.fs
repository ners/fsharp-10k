namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8123 = Foo of Foo8122 | Bar

[<RequireQualifiedAccess>]
module Foo8123 =
    let foo: Foo8123 = Foo8123.Foo Foo8122.foo
