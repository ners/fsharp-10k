namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo195 = Foo of Foo194 | Bar

[<RequireQualifiedAccess>]
module Foo195 =
    let foo: Foo195 = Foo195.Foo Foo194.foo
