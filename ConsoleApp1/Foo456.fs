namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo456 = Foo of Foo455 | Bar

[<RequireQualifiedAccess>]
module Foo456 =
    let foo: Foo456 = Foo456.Foo Foo455.foo
