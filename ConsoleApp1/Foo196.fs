namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo196 = Foo of Foo195 | Bar

[<RequireQualifiedAccess>]
module Foo196 =
    let foo: Foo196 = Foo196.Foo Foo195.foo
