namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo259 = Foo of Foo258 | Bar

[<RequireQualifiedAccess>]
module Foo259 =
    let foo: Foo259 = Foo259.Foo Foo258.foo
