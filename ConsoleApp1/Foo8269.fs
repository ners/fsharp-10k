namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8269 = Foo of Foo8268 | Bar

[<RequireQualifiedAccess>]
module Foo8269 =
    let foo: Foo8269 = Foo8269.Foo Foo8268.foo
