namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo645 = Foo of Foo644 | Bar

[<RequireQualifiedAccess>]
module Foo645 =
    let foo: Foo645 = Foo645.Foo Foo644.foo
